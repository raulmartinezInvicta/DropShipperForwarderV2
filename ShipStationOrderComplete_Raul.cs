using System;
using Newtonsoft.Json;
using System.Collections.Generic;
//using MerlinAgent;
using System.Linq;
using System.Runtime.InteropServices;
using System.Configuration;
using System.Text.RegularExpressions;

namespace Utils
{
    public class ShipStationOrder
    {
        public ShipStationOrder() { creatingOrder = false; }

        public ShipStationBillTo billTo { get; set; } //
        public string customerNotes { get; set; } //
        public string internalNotes { get; set; } //
        public List<ShipStationItem> items { get; set; } //
        public long orderId { get; set; }
        public string orderKey { get; set; } //
        public string orderNumber { get; set; } //
        public string paymentMethod { get; set; } //
        public string requestedShippingService { get; set; } //
        public ShipStationShipTo shipTo { get; set; } //
        public DateTime? orderDate { get; set; } //
        public DateTime? createDate { get; set; }
        public DateTime? modifyDate { get; set; }
        public DateTime? paymentDate { get; set; } //
        public DateTime? shipByDate { get; set; } //
        public string orderStatus { get; set; } //
        public long? customerId { get; set; }
        public string customerUsername { get; set; } //
        public string customerEmail { get; set; } //
        public double orderTotal { get; set; }
        public double amountPaid { get; set; } //
        public double taxAmount { get; set; } //
        public double shippingAmount { get; set; } //
        public bool gift { get; set; } //
        public string giftMessage { get; set; } //
        public string carrierCode { get; set; } //
        public string serviceCode { get; set; } //
        public string packageCode { get; set; } //
        public string confirmation { get; set; } //
        public DateTime? shipDate { get; set; } //
        public DateTime? holdUntilDate { get; set; }
        public ShipStationWeight weight { get; set; } //
        public ShipStationDimensions dimensions { get; set; } //
        public ShipStationInsuranceOptions insuranceOptions { get; set; } //
        public ShipStationInternationalOptions internationalOptions { get; set; } //
        public ShipStationAdvancedOptions advancedOptions { get; set; } //
        public List<long> tagIds { get; set; } //
        public long? userId { get; set; }
        public bool externallyFulfilled { get; set; }
        public string externallyFulfilledBy { get; set; }
        public string labelMessages { get; set; }

        public bool ShouldSerializeorderId() { return !creatingOrder; }
        public bool ShouldSerializecreateDate() { return !creatingOrder; }
        public bool ShouldSerializemodifyDate() { return !creatingOrder; }
        public bool ShouldSerializecustomerId() { return !creatingOrder; }
        public bool ShouldSerializeorderTotal() { return !creatingOrder; }
        public bool ShouldSerializeholdUntilDate() { return !creatingOrder; }
        public bool ShouldSerializeexternallyFulfilled() { return !creatingOrder; }
        public bool ShouldSerializeexternallyFulfilledBy() { return !creatingOrder; }
        public bool ShouldSerializelabelMessages() { return !creatingOrder; }
        public bool ShouldSerializeuserId() { return !creatingOrder; }
        public bool ShouldSerializeshipDate() { return !creatingOrder; }

        [JsonIgnore]
        public bool creatingOrder { get; set; }
        
        //public ShipStationOrder(eCommerceOrder merlinOrder, List<string> prefixToIgnoreItem)
        //{
        //    creatingOrder = true;

        //    billTo = new ShipStationBillTo()
        //    {
        //        name = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().FirstName + " " + merlinOrder.eCommerceOrderAddresses.FirstOrDefault().LastName,
        //        company = "",
        //        street1 = null,
        //        street2 = null,
        //        street3 = null,
        //        city = null,
        //        state = null,
        //        postalCode = null,
        //        country = null,
        //        phone = "",
        //        residential = null,
        //        addressVerified = null
        //    };

        //    shipTo = new ShipStationShipTo()
        //    {
        //        name = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().FirstName + " " + merlinOrder.eCommerceOrderAddresses.FirstOrDefault().LastName,
        //        company = "",
        //        street1 = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().Street,
        //        street2 = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().Street2,
        //        street3 = null,
        //        city = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().City,
        //        state = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().RegionID,
        //        postalCode = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().PostCode,
        //        country = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().Country,
        //        phone = merlinOrder.eCommerceOrderAddresses.FirstOrDefault().Telephone,
        //        residential = null
        //    };

        //    // TO BE DECIDED

        //    //string fullAddr = shipTo.street1 + " " + shipTo.street2;

        //    //Regex regexObj = new Regex(@"^(?:Post(?:al)? (?:Office )?|P[. ]?O\.? )?Box\b", RegexOptions.IgnoreCase | RegexOptions.Multiline);

        //    //if (regexObj.IsMatch(fullAddr))
        //    //{
        //    //    requestedShippingService = "Select Shipping Method - Basic Ground Shipping";
        //    //    carrierCode = "stamps_com";
        //    //    serviceCode = "usps_priority_mail";

        //    //}
        //    //else
        //    //{
        //    //    requestedShippingService = "Select Shipping Method - Basic Ground Shipping";
        //    //    carrierCode = "fedex";
        //    //    serviceCode = "fedex_home_delivery";
        //    //}

        //    requestedShippingService = merlinOrder.ShippingDesc;
        //    carrierCode = null;
        //    serviceCode = null;

        //    // adding insurance options - no insurance
        //    insuranceOptions = new ShipStationInsuranceOptions() { provider = null, insureShipment = false, insuredValue = 0 };

        //    internationalOptions = new ShipStationInternationalOptions() { contents = "merchandise", customsItems = new List<ShipStationCustomsItem>(), nonDelivery = "return_to_sender" };

        //    Int32.TryParse(ConfigurationManager.AppSettings["ssWarehouseID"], out int ssWarehouseID);
        //    Int32.TryParse(ConfigurationManager.AppSettings["ssStoreID"], out int ssStoreID);

        //    advancedOptions = new ShipStationAdvancedOptions()
        //    {
        //        warehouseId = ssWarehouseID,
        //        storeId = ssStoreID,
        //        nonMachinable = false,
        //        saturdayDelivery = false,
        //        containsAlcohol = false,
        //        mergedOrSplit = false,
        //        mergedIds = new List<long>(),
        //        parentId = null,
        //        customField1 = "",
        //        customField2 = "",
        //        customField3 = "",
        //        source = null,
        //        billToParty = null,
        //        billToAccount = null,
        //        billToPostalCode = null,
        //        billToCountryCode = null,
        //        billToMyOtherAccount = null
        //    };

        //    weight = new ShipStationWeight() { units = "pounds", WeightUnits = 1, value = Convert.ToDouble(merlinOrder.eCommerceOrderEntries.Sum(i => i.Weight)) };

        //    List<ShipStationItem> ssItems = new List<ShipStationItem>();

        //    foreach(var line in merlinOrder.eCommerceOrderEntries)
        //        if ((line.SourceCode == "cw") && (line.SimpleProdLineNo != 0) && (line.wasForwarded == 0) && (line.QtyOrdered > 0) 
        //            && (prefixToIgnoreItem.Where(i => i.Length < line.ItemLookupCode.Length && line.ItemLookupCode.Substring(0, i.Length) == i).Count() == 0)) // ignore items w/ sku prefixes found in ShippersSupplier
        //            ssItems.Add(new ShipStationItem()
        //            {
        //                lineItemKey = line.SimpleProdLineNo.ToString(),
        //                sku = line.ItemLookupCode,
        //                name = line.Name,
        //                imageUrl = null,
        //                quantity = line.QtyOrdered,
        //                unitPrice = Convert.ToDouble(line.Price - (line.DiscountAmount / line.QtyOrdered)),
        //                taxAmount = Convert.ToDouble(line.SalesTax),
        //                shippingAmount = null,
        //                warehouseLocation = null,
        //                options = new List<object>(),
        //                productId = line.ProductID,
        //                fulfillmentSku = null,
        //                adjustment = false,
        //                upc = null,
        //                weight = new ShipStationWeight() { units = "pounds", WeightUnits = 1, value = Convert.ToDouble(line.Weight) },
        //                eCommerceOrderEntryID = line.ID
        //            });

        //    items = ssItems;

        //    orderNumber = merlinOrder.OrderNumber.ToString();
        //    orderDate = paymentDate = merlinOrder.Time;
        //    shipByDate = null;
        //    orderStatus = "awaiting_shipment";
        //    customerUsername = merlinOrder.CustomerEmail;
        //    customerEmail = merlinOrder.CustomerEmail;

        //    shippingAmount = Convert.ToDouble(merlinOrder.ShippingAmount);
        //    //shippingAmount = 0;
        //    //orderTotal = Convert.ToDouble(merlinOrder.Total);
        //    orderTotal = (ssItems.Sum(i => (i.unitPrice * i.quantity) + i.taxAmount) ?? 0) + shippingAmount;
        //    //taxAmount = Convert.ToDouble(merlinOrder.SalesTax);
        //    taxAmount = ssItems.Sum(i => i.taxAmount) ?? 0;
        //    //amountPaid = Convert.ToDouble(merlinOrder.TotalPaid);
        //    amountPaid = orderTotal;

        //    customerNotes = "";
        //    internalNotes = "Order added by Merlin";
        //    gift = false;
        //    giftMessage = null;
        //    paymentMethod = null;
        //    packageCode = "package";
        //    confirmation = "none";
        //    holdUntilDate = null;
        //    tagIds = null;
        //    userId = null;
        //    externallyFulfilled = false;
        //    externallyFulfilledBy = null;
        //    labelMessages = null;

        //}

    }
    public class ShipStationItem
    {
        public ShipStationItem() { creatingOrder = true; }

        public string lineItemKey { get; set; }
        public string name { get; set; }
        public int quantity { get; set; }
        public string sku { get; set; }
        public long orderItemId { get; set; }
        public string imageUrl { get; set; }
        public ShipStationWeight weight { get; set; }
        public double unitPrice { get; set; }
        public double? taxAmount { get; set; }
        public double? shippingAmount { get; set; }
        public string warehouseLocation { get; set; }
        public List<object> options { get; set; }
        public long? productId { get; set; }
        public string fulfillmentSku { get; set; }
        public bool adjustment { get; set; }
        public string upc { get; set; }
        public DateTime? createDate { get; set; }
        public DateTime? modifyDate { get; set; }

        public bool ShouldSerializecreateDate() { return !creatingOrder; }
        public bool ShouldSerializemodifyDate() { return !creatingOrder; }

        [JsonIgnore]
        public bool creatingOrder { get; set; }
        [JsonIgnore]
        public int eCommerceOrderEntryID { get; set; } = 0;
    }
    public class ShipStationInternationalOptions
    {
        public string contents { get; set; }
        public List<ShipStationCustomsItem> customsItems { get; set; }
        public string nonDelivery { get; set; }
    }
    public class ShipStationInsuranceOptions
    {
        public string provider { get; set; }
        public bool insureShipment { get; set; }
        public double insuredValue { get; set; }
    }
    public class ShipStationDimensions
    {
        public string units { get; set; }
        public double length { get; set; }
        public double width { get; set; }
        public double height { get; set; }
    }
    public class ShipStationCustomsItem
    {
        public string customsItemId { get; set; }
        public string description { get; set; }
        public string quantity { get; set; }
        public string value { get; set; }
        public string harmonizedTariffCode { get; set; }
        public string countryOfOrigin { get; set; }
    }
    public class ShipStationBillTo
    {
        public string city { get; set; }
        public string company { get; set; }
        public string country { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string postalCode { get; set; }
        public bool? residential { get; set; }
        public string addressVerified { get; set; }
        public string state { get; set; }
        public string street1 { get; set; }
        public string street2 { get; set; }
        public string street3 { get; set; }
    }
    public class ShipStationAdvancedOptions
    {
        public long? warehouseId { get; set; }
        public bool nonMachinable { get; set; }
        public bool saturdayDelivery { get; set; }
        public bool containsAlcohol { get; set; }
        public bool mergedOrSplit { get; set; }
        public List<long> mergedIds { get; set; }
        public long? parentId { get; set; }
        public long? storeId { get; set; }
        public string customField1 { get; set; }
        public string customField2 { get; set; }
        public string customField3 { get; set; }
        public string source { get; set; }
        public string billToParty { get; set; }
        public string billToAccount { get; set; }
        public string billToPostalCode { get; set; }
        public string billToCountryCode { get; set; }
        public string billToMyOtherAccount { get; set; }
    }
    public class ShipStationShipTo
    {
        public string city { get; set; }
        public string company { get; set; }
        public string country { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string postalCode { get; set; }
        public bool? residential { get; set; }
        public string addressVerified { get; set; }
        public string state { get; set; }
        public string street1 { get; set; }
        public string street2 { get; set; }
        public string street3 { get; set; }
    }
    public class ShipStationWeight
    {
        public double value { get; set; }
        public string units { get; set; }
        public int WeightUnits { get; set; }
    }

    public class ShipStationShipmentItem
    {
        public int orderItemId { get; set; }
        public string lineItemKey { get; set; }
        public string sku { get; set; }
        public string name { get; set; }
        public object imageUrl { get; set; }
        public ShipStationWeight weight { get; set; }
        public int quantity { get; set; }
        public double unitPrice { get; set; }
        public double taxAmount { get; set; }
        public object shippingAmount { get; set; }
        public object warehouseLocation { get; set; }
        public object options { get; set; }
        public int productId { get; set; }
        public object fulfillmentSku { get; set; }
        public bool adjustment { get; set; }
        public object upc { get; set; }
        public DateTime createDate { get; set; }
        public DateTime modifyDate { get; set; }
    }

    public class ShipStationShipment
    {
        public int shipmentId { get; set; }
        public int orderId { get; set; }
        public string orderKey { get; set; }
        public string userId { get; set; }
        public string customerEmail { get; set; }
        public string orderNumber { get; set; }
        public DateTime createDate { get; set; }
        public string shipDate { get; set; }
        public double shipmentCost { get; set; }
        public double insuranceCost { get; set; }
        public string trackingNumber { get; set; }
        public bool isReturnLabel { get; set; }
        public object batchNumber { get; set; }
        public string carrierCode { get; set; }
        public string serviceCode { get; set; }
        public object packageCode { get; set; }
        public object confirmation { get; set; }
        public int warehouseId { get; set; }
        public bool voided { get; set; }
        public object voidDate { get; set; }
        public bool marketplaceNotified { get; set; }
        public object notifyErrorMessage { get; set; }
        public ShipStationShipTo shipTo { get; set; }
        public ShipStationWeight weight { get; set; }
        public ShipStationDimensions dimensions { get; set; }
        public ShipStationInsuranceOptions insuranceOptions { get; set; }
        public ShipStationAdvancedOptions advancedOptions { get; set; }
        public List<ShipStationShipmentItem> shipmentItems { get; set; }
        public object labelData { get; set; }
        public object formData { get; set; }
    }

    class ShipStationShipmentResponse
    {
        public List<ShipStationShipment> shipments { get; set; }
        public int total { get; set; }
        public int page { get; set; }
        public int pages { get; set; }
    }

}


