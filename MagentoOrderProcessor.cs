using CustomGeneralUtils;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Dynamic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Text;

namespace MerlinAgent
{
    class MagentoOrderProcessor
    {
        private MagentoConnection mageConn;
        private MagentoItemRouting itemData;

        public MagentoOrderProcessor(ref MagentoItemRouting routing)
        {
            mageConn = new MagentoConnection();
            itemData = routing;
        }

        public bool downloadOrders()
        {
            if (!mageConn.Authenticate()) return false;

            if (!loadOrdersIntoDB()) return false;

            if (!routePendingOrders()) return false;

            return true;
        }

        private bool routePendingOrders()
        {
            // send orders to ShopHQ

            using (var context = new MerlinEntities())
            {
                // get the item prefix list for lines that should be ignored for CW as they will be processed by another agent
                List<string> prefixIgnoreForCW = context.ShippersSuppliers.Where(i => i.ItemNumberPrefix != "NONE").Select(i => i.ItemNumberPrefix + "-").ToList();

                List<eCommerceOrder> orderQueue = context.eCommerceOrders
                    .Include(i => i.eCommerceOrderEntries)
                    .Include(i => i.eCommerceOrderAddresses)
                    .Where(i => i.isPendingForwarding == 1 && i.Status == "processing")
                    .OrderBy(i => i.Time)
                    .ToList();
                //List<eCommerceOrder> orderQueue = context.eCommerceOrders.Include(i => i.eCommerceOrderEntries).Include(i => i.eCommerceOrderAddresses).Where(i => i.OrderNumber == 50029334).OrderBy(i => i.Time).ToList();

                ShopHQConnection shqConn = new ShopHQConnection();
                ShipStationConnection ssConn = new ShipStationConnection();

                Logger.log("Processing orders on queue");

                foreach (eCommerceOrder orderCurr in orderQueue)
                {
                    Logger.log($"Processing Magento order { orderCurr.OrderNumber }...");

                    // ***** process order for ShopHQ

                    ShopHQOrder shqOrder = new ShopHQOrder(orderCurr);

                    if ((shqOrder.lines.Count > 0) && (shqConn.Authenticate()))
                    {
                        string response;

                        // post the order to SHQ via http endpoint call
                        if (shqConn.postOrder(shqOrder, out response))
                        {
                            Logger.log($"SHQ ROUTED: Order { shqOrder.orderNumber } with { shqOrder.lines.Count } lines successfully pushed to ShopHQ");

                            // match the ShopHQ order lines with their corresponding eCommerceOrderEntry lines
                            var entryList = orderCurr.eCommerceOrderEntries
                                .Join(shqOrder.lines, o => new { oNum = o.OrderNumber.ToString(), lineNo = o.SimpleProdLineNo }, s => new { oNum = shqOrder.orderNumber, lineNo = s.lineNumber }, (o, s) => new { ordEntry = o });

                            // set the wasForwarded flag for all the eCommerceOrderEntry lines that were successfully forwarded
                            foreach (var line in entryList) line.ordEntry.wasForwarded = 1;

                            // retrieve the details from the http exchange with the API endpoint
                            ConnectionResultStore httpXchgDetails = shqConn.getRequestDetails();

                            // log the data into the master json log
                            context.DataLogJSONs.Add(new DataLogJSON()
                            {
                                PayloadType = 4,
                                JSON = httpXchgDetails.requestPayload,
                                responseString = httpXchgDetails.resultBody,
                                urlString = httpXchgDetails.url,
                                wasProcessed = 1,
                                AddedDate = DateTime.Now,
                                EntityID = shqOrder.eCommerceOrderID
                            });
                        }
                        else
                            Logger.log($"SHQ returned a problem - Non 200-OK response. { shqOrder.lines.Sum(i => i.orderedQuantity) } item(s) of order { shqOrder.orderNumber } could not be delivered. ");
                    }

                    // ***** process order for CW

                    // lines with skus with known prefixes will be ignored and not processed for CW / ex. ZGT-
                    // that filtering is done on the ShipStationOrder constructor called on the next line
                    ShipStationOrder ssOrder = new ShipStationOrder(orderCurr, prefixIgnoreForCW);

                    if (ssOrder.items.Count > 0)
                    {
                        long ssOrderID;

                        // Create the Shipstation Order and retrieve the OrderID of the ss order created
                        if (ssConn.addNewOrder(ssOrder, out ssOrderID))
                        {
                            // create a CWOrder object for inserting the order lines in eCommerceFulfillment
                            CWOrder cwOrder = new CWOrder(ssOrder, ssOrderID);

                            // add all the lines for cw to the eCommerceFulfillment tbl
                            foreach (var line in cwOrder.lines)
                                context.eCommerceFulfillments.Add(line.getFulfillmentLine());

                            // set the wasForwarded flag accordingly on each eCommerceOrderEntry
                            foreach (var line in ssOrder.items) context.eCommerceOrderEntries.FirstOrDefault(i => i.ID == line.eCommerceOrderEntryID).wasForwarded = 1;

                            Logger.log($"CW ROUTED: Shipstation order { ssOrderID } created with { ssOrder.items.Sum(i => i.quantity) } item(s) / { cwOrder.lines.Count } Fulfillment lines created in Merlin");

                        }
                        else
                            Logger.log($"Shipstation returned a problem - Non 200-OK response. { ssOrder.items.Sum(i => i.quantity) } item(s) of order { orderCurr.OrderNumber } could not be relayed.");

                    }

                    // ****** process orders that need to be forwarded

                    var linesToDeliveryList = orderCurr.eCommerceOrderEntries.Where(i => i.SimpleProdLineNo != 0 && i.wasForwarded == 0 && i.QtyOrdered > 0)
                        .Join(
                            context.ShippersSuppliers.Where(i => i.ForwardToDeliveryQueue == 1),
                            e => e.SourceCode.ToUpper(),
                            s => s.NAME.ToUpper(),
                            (e, s) => new { eCommerceOrderEntryID = e.ID, s.eCommerceOrderDeliveryProfileID }
                        );

                    foreach (var line in linesToDeliveryList)
                    {
                        context.eCommerceOrderDeliveryQueues
                            .Add(new eCommerceOrderDeliveryQueue
                            {
                                DateCreated = DateTime.Now,
                                DeliveryComments = null,
                                DeliveryDate = null,
                                DeliveryStatus = 0,
                                eCommerceOrderEntryID = line.eCommerceOrderEntryID,
                                eCommerceOrderDeliveryProfileID = line.eCommerceOrderDeliveryProfileID
                            });

                        context.eCommerceOrderEntries.FirstOrDefault(i => i.ID == line.eCommerceOrderEntryID).wasForwarded = 1;
                    }

                    // if all the eCommerceOrderEntry have the wasForwarded flag set to 1 then set the isPendingForwarding flag of the parent eCommerceOrder to 1 too
                    // to signal that all the items in the order were forwarded
                    orderCurr.isPendingForwarding = (byte)((orderCurr.eCommerceOrderEntries.Where(i => i.wasForwarded == 0).Count() == 0) ? 0 : 1);

                    context.SaveChanges();

                    Logger.log($"Done with the order { orderCurr.OrderNumber }");
                }

                Logger.log("Finished pushing orders");

            }
            return true;
        }

        private bool loadOrdersIntoDB()
        {
            using (var context = new MerlinEntities())
            {

                OrderNumberListResponse orderNumberList;

                // get from DB the last Magento orders download event
                string lastOrdersFromDate = context.eCommerceMerlinOptions.FirstOrDefault(i => i.OptionKey == "LAST_ORDERS_DL_DT").OptionValue;

                if (!mageConn.getOrderList(lastOrdersFromDate, out string nextFromDate, out orderNumberList))
                {
                    Logger.log("Unable to get the order list to download from Magento");
                    return false;
                }

                context.eCommerceMerlinOptions.FirstOrDefault(i => i.OptionKey == "LAST_ORDERS_DL_DT").OptionValue = nextFromDate;

                List<eCommerceOrder> newOrders = new List<eCommerceOrder>();

                if (orderNumberList.items != null)
                {
                    if (!itemData.load(mageConn)) return false;

                    Dictionary<string, List<ItemRouting>> notRouted = new Dictionary<string, List<ItemRouting>>();

                    var newOrderList = orderNumberList.items
                        .GroupJoin(context.eCommerceOrders, o => o.entity_id, e => e.OrderID, (o, e) => new { o.entity_id, o.status, e })
                        .SelectMany(i => i.e.DefaultIfEmpty(), (o, e) => new { newOrderID = o.entity_id, newOrderStatus = o.status, eCommerceOrder = e });

                    foreach (var orderCmp in newOrderList)
                        if (orderCmp.eCommerceOrder == null)
                        {
                            // orderID could not be matched with the existing orders in the db with the left join - its a new order that needs to be downloaded
                            MagentoOrderComplete magentoOrder;

                            if (mageConn.getOrderDetail(orderCmp.newOrderID, out magentoOrder))
                            {
                                //context.eCommerceOrders.Add(magentoOrder.getMerlinOrder(itemData.getItemRouting(), ref notRouted));
                                newOrders.Add(magentoOrder.getMerlinOrder(itemData.getItemRouting(), ref notRouted));
                                
                                Logger.log($"Order { magentoOrder.IncrementId } successfully downloaded");
                            }
                            else
                            {
                                Logger.log($"Unable to download order with OrderId: { orderCmp.newOrderID } from Magento");

                                return false;
                            }

                        }
                        else
                        {
                            // the order already exists on the db - check if the status needs to be updated
                            if (orderCmp.newOrderStatus != orderCmp.eCommerceOrder.Status)
                            {
                                Logger.log($"Updating order { orderCmp.eCommerceOrder.OrderNumber } status from \"{ orderCmp.eCommerceOrder.Status }\" to \"{ orderCmp.newOrderStatus }\"");

                                // the order has a new status - update the order in the db
                                orderCmp.eCommerceOrder.Status = orderCmp.newOrderStatus;

                                // add a new order status history entry
                                orderCmp.eCommerceOrder.eCommerceOrderStatusHistories.Add(new eCommerceOrderStatusHistory() { Status = orderCmp.newOrderStatus, AddedOn = DateTime.Now });
                            }

                        }

                    // check if there is any order with routing issues
                    if (notRouted.Count != 0)
                    {
                        Logger.log($"WARNING: Unroutable item(s) found in orders { String.Join(", ", notRouted.Keys) } - Sending notification email");

                        // send email notifying of routing problems in orders
                        emailMessaging.sendNotification("rrodriguez@invictastores.com", "TCO ORDER Routing issue",
                            "The following order items cannot be routed to fulfillment centers:" + Environment.NewLine + Environment.NewLine
                            + String.Join(Environment.NewLine, notRouted.SelectMany(i => i.Value, (i, f) => new { line = $"Item [{ f.sku }] in order { i.Key } is { f.source }" }).Select(i => i.line))
                        );
                    }
                }

                try
                {
                    context.eCommerceOrders.AddRange(newOrders);
                    
                    context.SaveChanges();
                }
                catch (DbEntityValidationException e)
                {
                    StringBuilder errorMsg = new StringBuilder("The following DATA VALIDATION EXCEPTIONS occurred while processing orders:" + Environment.NewLine + Environment.NewLine);

                    foreach (var eve in e.EntityValidationErrors)
                    {
                        StringBuilder err = new StringBuilder($"Order { eve.Entry.CurrentValues.GetValue<object>("OrderNumber") } has the following validation errors: " );

                        foreach (var ve in eve.ValidationErrors) err.Append($"[{ ve.PropertyName }]: \"{ eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName) }\" - { ve.ErrorMessage }");

                        Logger.log($"DATA VALIDATION EXCEPTION: { err }");

                        errorMsg.Append(err + Environment.NewLine + Environment.NewLine);
                    }

                    Logger.log("Magento orders download interrupted!");

                    emailMessaging.sendNotification("rrodriguez@invictastores.com;vjayaram@invictastores.com", "Merlin Order Processing ERROR", errorMsg.ToString() + "Order processing stopped!");

                    return false;
                }
                catch (Exception e)
                {
                    Logger.log($"GENERAL EXCEPTION: { e.Message }");

                    if (e.InnerException != null)
                    { 
                        List<String> kvpData = new List<string>();
                        string baseExceptionMsg = string.Empty;

                        do
                        {
                            foreach (DictionaryEntry kvp in e.Data) kvpData.Add($"[{ kvp.Key }:{ kvp.Value }]");
                            if (e.InnerException == null) baseExceptionMsg = e.Message;
                        } while ((e = e.InnerException) != null);

                        Logger.log($"BASE EXCEPTION: { baseExceptionMsg } - DATA: { String.Join(" / ", kvpData) ?? "<NONE>" }");
                    }

                    emailMessaging.sendNotification("rrodriguez@invictastores.com;vjayaram@invictastores.com", "Merlin Order Processing ERROR"
                        , "The following GENERAL EXCEPTION occurred while processing orders:" + Environment.NewLine + Environment.NewLine + e.Message + Environment.NewLine + Environment.NewLine + "Order processing stopped!");

                    return false;
                }

                return true;

            }

        }

    }

    public class ItemRouting
    {
        public string order { get; set; }
        public string sku { get; set; }
        public string source { get; set; }
    }
}
