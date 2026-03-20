using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.IO;
using System.Data.SqlClient;
using Utils;
using System.Diagnostics;
using System.Threading;
using System.Configuration;

namespace DropShipperForwarder
{

    public class IpConfig
    {
        public static string _remoteserver = "127.0.0.1";
        public static string _remoteport = "20001";
        public static string _localserver = "127.0.0.1";
        public static string _localport = "";
        public static string _remoteuser = "sa";
        public static string _remotepass = "Rte123456";
    }

    class Program
    {
        //public static List<Root> MagentoStockFix;
        public static int _ID = 0;
        public static string prevOrderNumber = "";
        public static string _machine = "";
        public static string conn_str_prod = "";
        public static string conn_str_AUX = "";
        public static string[] EntryIDs = new string[100];
        public static string[] OrdersNo = new string[1000];
        public static string[] ItemIDs = new string[1000];
        public static string[] _Method = new string[5];
        public static string[] DB = new string[5];
        public static string[] CompanyID = new string[5];
        public static string[] ShipperSupplierID = new string[5];
        public static string[] APIurl = new string[5];
        public static string[] CancelAPIurl = new string[5];
        public static string[] CancelPrefix = new string[5];
        public static string[] APIkey = new string[5];
        public static string[] APIkeyValue = new string[5];
        public static string[] SupplierPrefix = new string[5];
        public static string[] QueryFile = new string[5];
        public static string[] SupplierShippingMethod = new string[5];
        public static int _j = 0; // Number of Orders - Items in Zager IS fulfillment
        public static int QtyDB = 0;
        public static int _index = 0;
        public static bool _test = false; // true for test purpose, should be false in prod
        public static string _dumbAPI = "YOYOYO"; // place a dumb string here like YOYOYO to avoid calling the real API, or leave empty for real live test
        public static bool _APIresult;
        public static bool[] APIresult = new bool[1000];

        static void Main(string[] args)
        {

            _machine = Environment.MachineName;
            Console.WriteLine(_machine);
            Console.WriteLine("DropShipperForwarder v. 12/18/2024-1607");
            // 12/18/2024-1607  Added Status = 2 when update ecommercefulfillment when identity is set in isConsOrdered
            // 03/22/2023-0933  SQLQuery0.sql changed to avoid orders already sent to Zager or product not found
            // 07/09/2022-1057  Moved _j to public. OrderNo, ItemIDs to inside the Zager API call
            // 07/08/2022-0906  Take that remain ammount if Zager Out of Stock has something if the given item
            // 07/07/2022-0831  Call to cancelation API moved to inside the while Zager API call
            // 07/06/2022-1202  Added logic to remove the Out of Stock item and resend the good ones to Zager
            // 06/14/2022-1031  Timeout for InvictaAPI to 10 seconds max
            // 05/11/2022-1225  Added shipment method in all selects, not using the one in App.config file
            // 05/06/2022-1146  Removed extra recursivity in the fulfillment update loop (moved outside the APIresult loop, not inside)
            // 01/24/2022-1409  Only one Consignment for all the orders sent to Zager during the sync
            // 12/13/2021-1027  Resume cancelacion via API
            // 11/23/2021-1720  Added check of success!=false to write datalogJSON Status
            // 11/22/2021-1622  Stopped cancelacion API call due errors (line 399)
            // 11/18/2021-1306  Fixed null return from Magento Call
            // 10/28/2021-1122  Added APIresult flag to receive the API return for dataLogJSON
            // 10/27/2021-0920  Added the MySQL call to check cancel and refund updating eCommerceORderEntry fields 
            // 10/22/2021-0907  Avoid processing canceled and completed orders
            // 10/15/2021-0913  Added APIresult = false in the API call proc and APIresult array for each call
            // 8/5/2021-1125    Changed Carrier to UPS GROUND in Zager
            // 7/27/2021-1259   Added changes for Ashford, test OK
            // 7/16/2021-0900   Added Zager Invicta Stores Page
            // 7-7-2021-1014    Added ASHFORD Method by email
            // 6-30-2021 12:27  _ID is from Order not entry, changed SET position
            // 6-29-2021 14:04  Removed the customer_firstname, email and lastname at Zager request (Jay)
            // 6-24-2021 16:51  Removed customer billing information at Zager request
            // 6-24-2021 10:04  Added multiple source-dest in base at arguments (default= 1 TCO)
            // 3-16-2021 12:43  complete overhaul of code to get rid of repetition, looking for details via API (orders,sku,etc)

            switch (args.Length) // read if any argument (which dataset use) 0= IS, 1= TCO
            {
                case 1:
                    _index = Convert.ToInt32(args[0]);
                    break;
                default:
                    _index = 1;
                    break;
            }
            // get the companyID from App.Config: 6= Zager
            QtyDB = Convert.ToInt32(ConfigurationManager.AppSettings.Get("QtyDB"));
            for (int i = 0; i < QtyDB; i++)
            {
                _Method[i] = ConfigurationManager.AppSettings.Get("Method" + i.ToString()); // Can be the words: token, email or empty string for ID and pass
                CompanyID[i] = ConfigurationManager.AppSettings.Get("CompanyID" + i.ToString());
                ShipperSupplierID[i] = ConfigurationManager.AppSettings.Get("ShipperSupplierID" + i.ToString()); // Supplier ID as is in ShipperSupplier table
                DB[i] = ConfigurationManager.AppSettings.Get("DB" + i.ToString());
                APIurl[i] = ConfigurationManager.AppSettings.Get("APIurl" + i.ToString()); // Destination API URL or destination Delivery Queue table
                CancelAPIurl[i] = ConfigurationManager.AppSettings.Get("CancelAPIurl" + i.ToString()); // Cancellation API URL 
                CancelPrefix[i] = ConfigurationManager.AppSettings.Get("CancelPrefix" + i.ToString()); // Cancellation API Prefix (company)
                APIkey[i] = ConfigurationManager.AppSettings.Get("APIkey" + i.ToString());
                APIkeyValue[i] = ConfigurationManager.AppSettings.Get("APIkeyValue" + i.ToString());
                QueryFile[i] = ConfigurationManager.AppSettings.Get("QueryFile" + i.ToString());
                SupplierPrefix[i] = ConfigurationManager.AppSettings.Get("SupplierPrefix" + i.ToString());
                SupplierShippingMethod[i] = ConfigurationManager.AppSettings.Get("SupplierShippingMethod" + i.ToString()); // NOT IN USE, coming from SQL select
            }

            //APIurl = "https://thecloseout.com/rest/all/V1/"; // production URL
            // Credentials wired in code
            //String client_id = "jjortiz"; // ConfigurationManager.AppSettings.Get("client_id");
            //String client_secret = "BzQ9iIZps#M%FQ2021"; // ConfigurationManager.AppSettings.Get("client_secret");
            String conn_str_DEV = ConfigurationManager.AppSettings.Get("conn_str_DEV").Replace("database=Merlin", "database=" + DB[_index]);
            conn_str_AUX = ConfigurationManager.AppSettings.Get("conn_str_AUX").Replace("database=Merlin", "database=" + DB[_index]);
            conn_str_prod = ConfigurationManager.AppSettings.Get("conn_str_prod").Replace("database=Merlin", "database=" + DB[_index]);
            Logger.init("DropShipperForwarder-" + _index + ".log");
            // Use TCO stage for test purpose - change _test flag to false for prod
            if (_test)
                conn_str_AUX = conn_str_DEV;

            // Database opened for Procedure calls and Update the resulting AddressValidation Table rows
            dataAccess docInventst = new dataAccess("docInventst");
            SqlConnection conn0 = new SqlConnection();
            if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                conn0 = docInventst.OpenSqlDatabase(conn_str_prod);
            else
                conn0 = docInventst.OpenSqlDatabase(conn_str_AUX);

            Logger.log("-- BEGIN PROCESSING --");

            // POST to request the token
            //var client = new RestClient(APIurl + "integration/admin/token");
            //client.Timeout = -1;
            //var request = new RestRequest(Method.POST);
            //request.RequestFormat = DataFormat.Json;
            //request.AddJsonBody(new { username = client_id, password = client_secret });
            ////request.AddParameter("username", client_id);
            ////request.AddParameter("password", client_secret);
            ////request.AddParameter("grant_type", "client_credentials");
            //IRestResponse response = client.Execute(request);
            //String Token = "";
            //try
            //{
            //    // Root2 createToken = JsonConvert.DeserializeObject<Root2>(response.Content);
            //    Token = response.Content.Substring(1, 32);
            //}
            //catch (Exception _e)
            //{
            //    Console.WriteLine(response.Content);
            //    //OrderStatus = "Not exists";
            //    Logger.log("\tError getting Token: " + response.Content + " exception: " + _e.ToString());
            //    conn0.Close();
            //    Logger.log("-- END PROCESSING --");
            //    return;
            //}

            // Select the orders in processing status, simple items and before 11-17-2020
            String tmpSQL = System.IO.File.ReadAllText(QueryFile[_index]);
            tmpSQL = tmpSQL.Replace("PEPEELCOJO", SupplierPrefix[_index]); // I.e. replace for Zager replace PEPEELCOJO for ZG- or ZGT- (in use Zager TCO and ASHFORD)
            dataAccess eCOrders = new dataAccess("eCOrders");
            DataSet dtseCOrders = new DataSet();
            if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                dtseCOrders = eCOrders.QrySqlDatabase(conn_str_prod, tmpSQL, null);
            else
                dtseCOrders = eCOrders.QrySqlDatabase(conn_str_AUX, tmpSQL, null);
            DataTable tbleCOrders = dtseCOrders.Tables["eCOrders"];
            //int prevOrderID = 0;

            String ItemLookupCode = "";
            String ConsignmentSupplierID = "";
            String QtyOrdered = "";

            ZagerConnection.ZagerOrderComplete ZagerOrder = new ZagerConnection.ZagerOrderComplete();
            ZagerOrder.order_lines = new List<ZagerConnection.OrderLine>();
            ZagerConnection.ZagerOrderResult ZagerOrderResult = new ZagerConnection.ZagerOrderResult();
            int _i = 0; // Entry IDs for email to ASHFORD
            int _k = 0; // API results
            foreach (DataRow row in tbleCOrders.Rows)
            {
                String OrderNumber = row["OrderNumber"].ToString();
                // If is a new Order and not the first line, process the data to Supplier
                if (prevOrderNumber != OrderNumber && prevOrderNumber != "")
                {
                    // call the API
                    CallAPI(conn0, docInventst, ZagerOrder);
                    APIresult[_k] = _APIresult;
                    _k += 1;
                    ZagerOrder = new ZagerConnection.ZagerOrderComplete();
                    ZagerOrder.order_lines = new List<ZagerConnection.OrderLine>();
                    ZagerOrderResult = new ZagerConnection.ZagerOrderResult();
                    EntryIDs = new string[100];
                    _i = 0;
                }
                ZagerOrder.purchase_order_number = OrderNumber;
                ZagerOrder.shipping_method = row["ShippingDesc"].ToString(); //SupplierShippingMethod[_index];
                //ZagerOrder.customer_email = row["ContactEmail"].ToString(); 
                //ZagerOrder.customer_firstname = row["FirstName"].ToString(); 
                //ZagerOrder.customer_lastname = row["LastName"].ToString(); 
                //ZagerOrder.customer_company = "N/A";
                //ZagerOrder.customer_billing_city = row["City"].ToString(); 
                //ZagerOrder.customer_billing_address = row["Street"].ToString() + " " + row["Street2"].ToString();
                //ZagerOrder.customer_billing_country = row["Country"].ToString();
                //ZagerOrder.customer_billing_postal = row["PostCode"].ToString();
                //ZagerOrder.customer_billing_state = row["RegionID"].ToString();
                ZagerOrder.customer_delivery_name = row["FirstName"].ToString() + " " + row["LastName"].ToString();
                ZagerOrder.customer_delivery_city = row["City"].ToString();
                ZagerOrder.customer_delivery_address = row["Street"].ToString() + " " + row["Street2"].ToString();
                ZagerOrder.customer_delivery_country = row["Country"].ToString(); 
                ZagerOrder.customer_delivery_postal = row["PostCode"].ToString();
                ZagerOrder.customer_delivery_state = row["RegionID"].ToString();
                ItemLookupCode = row["ItemLookupCode"].ToString();
                ////SimpleProdLineNo = row["SimpleProdLineNo"].ToString();            
                QtyOrdered = Convert.ToInt32(row["RealQty"]).ToString();
                _ID = Convert.ToInt32(row["ID"]);
                EntryIDs[_i] = row["EntryID"].ToString(); // For email to Ashford
                _i += 1;
                // To update ecommercefulfillment on Zager orders
                //OrdersNo[_j] = OrderNumber;
                //ItemIDs[_j] = SupplierPrefix[_index].Length == 0 ? ItemLookupCode : ItemLookupCode.Replace(SupplierPrefix[_index], "");
                //_j += 1;
                ZagerOrder.order_lines.Add(new ZagerConnection.OrderLine() { product_number = SupplierPrefix[_index].Length == 0 ? ItemLookupCode : ItemLookupCode.Replace(SupplierPrefix[_index], ""), amount = QtyOrdered });
                prevOrderNumber = OrderNumber;
                ConsignmentSupplierID = row["SimpleProdLineNo"].ToString(); // Only for Zager IS
            }
            if (prevOrderNumber != "") // Last SKU Line
            {
                CallAPI(conn0, docInventst, ZagerOrder);
                APIresult[_k] = _APIresult;
                _k += 1;
                if (_index == 0) // For zager orders on IS only and if the API order was valid
                {
                    String Identity = "";
                    for (int k = 0; k < _k; k++)
                    {
                        if (APIresult[k]) // Check if the API return was ok result
                        {
                            if (Identity == "")
                            {
                                tmpSQL = "insert into InvictaAUX.dbo.eCommerceConsignmentOrder(DatePlaced, ConsignmentSupplierID) " +
                                        " values(getdate(), " + ConsignmentSupplierID + "); " +
                                        " select @@IDENTITY as Ident;";
                                dataAccess eCOrders2 = new dataAccess("eCOrders2");
                                DataSet dtseCOrders2 = new DataSet();
                                if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                                    dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_prod, tmpSQL, null);
                                else
                                    dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_AUX, tmpSQL, null);
                                DataTable tbleCOrders2 = dtseCOrders2.Tables["eCOrders2"];
                                
                                foreach (DataRow row in tbleCOrders2.Rows)
                                {
                                    Identity = row["Ident"].ToString();
                                }
                                break;
                            }
                        }
                    }
                    if (Identity != "") // If was created the ConsignmentOrder Entry then update eCommerceFulfillment
                        for (int i = 0; i < _j; i++) // Update eCommerceFulfillment with the ID taken at ConsignmentOrder insertion
                        {
                            tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceFulfillment SET isConsOrdered= " + Identity + ", Status = 2 where [Location] = 'E-CONS01'  AND Status!= 10 AND OrderNo='" + OrdersNo[i] + "' and ItemLookupCode='" + ItemIDs[i] + "'" + " and isConsOrdered= 0";
                            String _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                            //if (!String.IsNullOrEmpty(_result))
                            Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated eCommerceFulfillment Ordernumber: " + OrdersNo[i] + " Item: " + ItemIDs[i] + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                            Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated eCommerceFulfillment Ordernumber: " + OrdersNo[i] + " Item: " + ItemIDs[i] + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                        }
                    else
                    {
                        Logger.log("ERROR: Zager could not fulfill any item");
                        Console.WriteLine("ERROR: Zager could not fulfill any item");
                    }
                }

            }
            conn0.Close();
            Logger.log("-- END PROCESSING --");
        }
        public static void CallAPI(SqlConnection conn0, dataAccess docInventst, ZagerConnection.ZagerOrderComplete ZagerOrder)
        {
            String tmpSQL = "";
            String _result = "";
            _APIresult = false;
            if (_Method[_index] == "email") // ASHFORD or othes, NOT ZAGER!
            {
                for (int i = 0; i < ZagerOrder.order_lines.Count; i++)
                {
                    // Insert in eCommerceOrderDeliveryQueue
                    tmpSQL = "INSERT INTO " + APIurl[_index] + " (eCommerceOrderEntryID,DeliveryStatus,DeliveryDate,DeliveryComments,DateCreated,ShipperSupplierID) " + " VALUES (" + EntryIDs[i] +
                            ",0,'" + DateTime.Now.ToString("M/d/yyyy") + "','Delivered by eMail','" + DateTime.Now.ToString("M/d/yyyy") + "'," + ShipperSupplierID[_index] + ")";
                    _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                    //if (!String.IsNullOrEmpty(_result))
                    Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + " INSERT Ordernumber: " + EntryIDs[i] + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                    Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + " INSERT Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                    // Update .eCommerceOrderEntry
                    tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceOrderEntry SET wasForwarded= 1 where OrderNumber='" + prevOrderNumber + "' and ItemLookupCode='" + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + "'";
                    _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                    //if (!String.IsNullOrEmpty(_result))
                    Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + " UPDATE eCommerceOrderEntry Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                    Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + " UPDATE eCommerceOrderEntry Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                }

                // Check if the order is completed
                tmpSQL = "select top 1 * from " + DB[_index] + ".dbo.eCommerceOrderEntry where OrderNumber= '" + prevOrderNumber + "' and wasForwarded= 0;";
                dataAccess eCOrders2 = new dataAccess("eCOrders2");
                DataSet dtseCOrders2 = new DataSet();
                if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                    dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_prod, tmpSQL, null);
                else
                    dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_AUX, tmpSQL, null);
                DataTable tbleCOrders2 = dtseCOrders2.Tables["eCOrders2"];
                // Is the Order completed? (all wasForwarded = 1)
                if (tbleCOrders2.Rows.Count == 0)
                {
                    // the Order is completed can set the isPendingForwarding to false
                    tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceOrder SET isPendingForwarding= 0 where OrderNumber='" + prevOrderNumber + "';";
                    _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);

                    Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated isPendingForwarding OrderNumber: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                    Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated isPendingForwarding OrderNumber: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));

                    // Add DataLogJSON
                    //tmpSQL = " EXECUTE " + DB[_index] + ".[dbo].[SP_DataLogJSON] " + CompanyID[_index] + ",'" + request3.Parameters[1].Value.ToString().Replace("'", "´") + "',1,'" + response3.Content + "','" + APIurl[_index] + "'," + _ID.ToString();
                    //_result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);

                    //Logger.log("Inserted DataLogJSON OrderNumber: " + prevOrderNumber + " result: " + _result);
                    //Console.WriteLine("Inserted DataLogJSON OrderNumber: " + prevOrderNumber + " result: " + _result);
                }
            }
            else
            {
                ZagerConnection.ZagerOrderResult ZagerOrderResult = new ZagerConnection.ZagerOrderResult();
                bool _noerror = true;
                while (_noerror)
                {
                    ZagerOrderResult = new ZagerConnection.ZagerOrderResult();
                    // call the API
                    var client3 = new RestClient(APIurl[_index] + (_test ? _dumbAPI : ""));
                    client3.Timeout = -1;
                    var request3 = new RestRequest(Method.POST);
                    request3.AddHeader(APIkey[_index], APIkeyValue[_index]);
                    request3.RequestFormat = DataFormat.Json;
                    request3.AddJsonBody(JsonConvert.SerializeObject(ZagerOrder));
                    IRestResponse response3 = client3.Execute(request3);
                    _APIresult = response3.IsSuccessful;
                    try
                    {
                        ZagerOrderResult = JsonConvert.DeserializeObject<ZagerConnection.ZagerOrderResult>(response3.Content);
                    }
                    catch (Exception e)
                    {
                        _result = (_test ? "IN TEST MODE " : "ERROR: Bad URL? ") + e.Message;
                        Logger.log(_result);
                        Console.WriteLine(_result);
                        ZagerOrderResult.success = "false";
                    }
                    if (_test && _dumbAPI != "")
                    {
                        _APIresult = true;
                        ZagerOrderResult.success = "999999"; // only for tests
                        ZagerOrderResult.error = new List<string> { "TEST" };
                    }
                    String _error = ZagerOrderResult.error.Count == 0 ? "OK" : ZagerOrderResult.error[0];
                    //String _error= String.IsNullOrEmpty(ZagerOrderResult.error) ? "OK" : ZagerOrderResult.error;
                    _result = "Order Number: " + ZagerOrder.purchase_order_number + " Result: " + ZagerOrderResult.success + " Error: " + _error;
                    Logger.log(_result);
                    Console.WriteLine(_result);
                    // Add DataLogJSON
                    tmpSQL = " EXECUTE " + DB[_index] + ".[dbo].[SP_DataLogJSON] " + CompanyID[_index] + ",'" + request3.Parameters[1].Value.ToString().Replace("'", "´") + "'," + (_APIresult && ZagerOrderResult.success != "false" ? "1" : "2") + ",'" + response3.Content + "','" + APIurl[_index] + "'," + _ID.ToString();
                    _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                    Logger.log("Inserted DataLogJSON OrderNumber: " + prevOrderNumber + " result: " + _result);
                    Console.WriteLine("Inserted DataLogJSON OrderNumber: " + prevOrderNumber + " result: " + _result);
                    if (ZagerOrderResult.success != "false")
                    {
                        if (_Method[_index] != "fulfillment") // This is for Zager TCO that do not use fulfillment method
                        {
                            // Write the results in  tables
                            // Update eCommerceOrderEntry items wasForwarded to 1
                            for (int i = 0; i < ZagerOrder.order_lines.Count; i++)
                            {
                                tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceOrderEntry SET wasForwarded= 1 where OrderNumber='" + prevOrderNumber + "' and ItemLookupCode='" + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + "'";
                                _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                                //if (!String.IsNullOrEmpty(_result))
                                Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated Entry Returns: " + ZagerOrderResult.success + " Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                                Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated Entry Returns: " + ZagerOrderResult.success + " Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[i].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                            }
                            // Find if exists any Entry not forwarded in the Order
                            tmpSQL = "select top 1 * from " + DB[_index] + ".dbo.eCommerceOrderEntry where OrderNumber= '" + prevOrderNumber + "' and wasForwarded= 0;";
                            dataAccess eCOrders2 = new dataAccess("eCOrders2");
                            DataSet dtseCOrders2 = new DataSet();
                            if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                                dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_prod, tmpSQL, null);
                            else
                                dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_AUX, tmpSQL, null);
                            DataTable tbleCOrders2 = dtseCOrders2.Tables["eCOrders2"];
                            // Is the Order completed? (all wasForwarded = 1)
                            if (tbleCOrders2.Rows.Count == 0)
                            {
                                // the Order is completed can set the isPendingForwarding to false
                                tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceOrder SET isPendingForwarding= 0 where OrderNumber='" + prevOrderNumber + "';";
                                _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);

                                Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated isPendingForwarding OrderNumber: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                                Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated isPendingForwarding OrderNumber: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ZagerOrder.order_lines.Count; i++)
                            {
                                OrdersNo[_j] = prevOrderNumber;
                                ItemIDs[_j] = SupplierPrefix[_index].Length == 0 ? ZagerOrder.order_lines[i].product_number : ZagerOrder.order_lines[i].product_number.Replace(SupplierPrefix[_index], "");
                                _j += 1;
                            }                  
                        }
                        _APIresult = true;
                    }
                    else
                    {
                        // try item cancelation via API
                        InvictaAPI.CancelItems CancelItems = new InvictaAPI.CancelItems();
                        CancelItems.cancelItems = new List<InvictaAPI.CancelItem>();
                        _APIresult = false;
                        //return; // Returning due error in cancelation API (comment after fix)
                        if (ZagerOrderResult.error[0] != null && ZagerOrderResult.error[0].Contains("We currently only have")) // If the error is no stock
                        {
                            int _init = ZagerOrderResult.error[0].IndexOf("Model ") + 6;
                            int _end = ZagerOrderResult.error[0].IndexOf(". Please");
                            String _model = ZagerOrderResult.error[0].Substring(_init, _end - _init); // SupplierPrefix[_index] + 
                            int _stindex = ZagerOrder.order_lines.FindIndex(x => x.product_number.Contains(_model));
                            tmpSQL = "select a.* from openquery( " + (CancelPrefix[_index] == "Invicta" ? "MAGE_IS" : "MAGE_TCO") + ", 'select a.increment_id,a.state,a.status,a.base_grand_total,a.base_subtotal,a.discount_amount,a.base_tax_amount " +
                                    " , CAST(DATE_ADD(a.created_at, INTERVAL - 4 HOUR) AS DATE) AS _Date, a.customer_email,a.customer_firstname,a.customer_lastname" +
                                    " ,b.sku " +
                                    " ,b.qty_ordered" +
                                    " ,b.qty_canceled" +
                                    " ,b.qty_shipped" +
                                    " ,b.qty_refunded" +
                                    " ,b.product_type" +
                                    " ,b.price,b.base_row_total,b.base_tax_invoiced,b.base_discount_amount,c.street,c.telephone,c.city,c.region,c.country_id,c.postcode" +
                                    " FROM sales_order as a, sales_order_item as b, sales_order_address as c" +
                                    " WHERE a.entity_id = b.order_id and a.increment_id = ''" + prevOrderNumber + "'' and (b.sku = ''" + SupplierPrefix[_index] + _model + "'' or b.sku = ''" + _model + "'')" +
                                    " and a.entity_id = c.parent_id and c.address_type = ''shipping''" +
                                    " order by a.increment_id') as a";
                            dataAccess eCOrders3 = new dataAccess("Magento");
                            DataSet dtseCOrders3 = new DataSet();
                            if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                                dtseCOrders3 = eCOrders3.QrySqlDatabase(conn_str_prod, tmpSQL, null);
                            else
                                dtseCOrders3 = eCOrders3.QrySqlDatabase(conn_str_AUX, tmpSQL, null);
                            DataTable tbleCOrders3 = dtseCOrders3.Tables["Magento"];

                            int _Qty = 0;
                            int _Qtycanceled = 0;
                            int _Qtyrefunded = 0;
                            string _ProductType = "";
                            _APIresult = true;
                            foreach (DataRow row in tbleCOrders3.Rows)
                            {
                                _Qtycanceled = Convert.ToInt32(row["qty_canceled"]);
                                _Qtyrefunded = Convert.ToInt32(row["qty_refunded"]);
                                _ProductType = row["product_type"].ToString();
                                _Qty = Convert.ToInt32(row["qty_ordered"]) - Convert.ToInt32(row["qty_shipped"]) - _Qtycanceled - _Qtyrefunded;
                            }
                            if (_Qty > 0) // If it is alive in magento, call the cancelation API
                            {
                                CancelItems.orderNumber = prevOrderNumber;
                                CancelItems.userName = "DropShipperForwarder";
                                CancelItems.prefix = CancelPrefix[_index];
                                CancelItems.reason = "Out of Stock";
                                _init = ZagerOrderResult.error[0].IndexOf("only have ") + 10;
                                _end = ZagerOrderResult.error[0].IndexOf(" in stock");
                                int _qty = Convert.ToInt32(ZagerOrderResult.error[0].Substring(_init, _end - _init));

                                CancelItems.cancelItems.Add(new InvictaAPI.CancelItem() { itemNumber = _model, quantity = Convert.ToInt32(ZagerOrder.order_lines[_stindex].amount)-_qty, reStockCode = "" });
                                // call the API
                                var client4 = new RestClient(CancelAPIurl[_index] + (_test ? _dumbAPI : ""));
                                client4.Timeout = 120000; // WaitCallback 2 minutes
                                var request4 = new RestRequest(Method.POST);
                                //request4.AddHeader(APIkey[_index], APIkeyValue[_index]);
                                request4.RequestFormat = DataFormat.Json;
                                request4.AddJsonBody(JsonConvert.SerializeObject(CancelItems));
                                IRestResponse response4 = client4.Execute(request4);
                                _APIresult = response4.IsSuccessful;
                                _result = response4.Content == "" ? response4.ErrorMessage : response4.Content;
                                if (_test && _dumbAPI != "")
                                {
                                    _APIresult = true; // only for tests
                                    _result = "Test";
                                }
                                //if (_result == "200")
                                //{

                                //}
                                // Add DataLogJSON Cancellation API
                                tmpSQL = " EXECUTE " + DB[_index] + ".[dbo].[SP_DataLogJSON] " + CompanyID[_index] + CompanyID[_index] + ",'" + request4.Parameters[0].Value.ToString().Replace("'", "´") + "'," + (_APIresult ? "1" : "2") + ",'" + _result + "','" + CancelAPIurl[_index] + "'," + _ID.ToString();
                                _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                                Logger.log("Inserted DataLogJSON CancelOrder: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                                Console.WriteLine("Inserted DataLogJSON CancelOrder: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                            }
                            if (_APIresult) // If was cancelled in Magento or was posted in the Cancel API update eCommerceOrderEntry
                            {
                                // Write the results in  tables
                                // Update eCommerceOrderEntry items wasForwarded to 1
                                tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceOrderEntry SET wasForwarded= 1, QtyCancelled =" + _Qtycanceled.ToString() + ", QtyRefunded= " + _Qtyrefunded.ToString() + " where OrderNumber='" + prevOrderNumber + "' and ItemLookupCode='" + SupplierPrefix[_index] + ZagerOrder.order_lines[_stindex].product_number + "' and ProductType = '" + _ProductType + "'";
                                _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);
                                //if (!String.IsNullOrEmpty(_result))
                                Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated Entry API call: " + _APIresult + " Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[_stindex].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                                Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated Entry API call: " + _APIresult + " Ordernumber: " + prevOrderNumber + " Item: " + SupplierPrefix[_index] + ZagerOrder.order_lines[_stindex].product_number + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));

                                // Find if exists any Entry not forwarded in the Order
                                tmpSQL = "select top 1 * from " + DB[_index] + ".dbo.eCommerceOrderEntry where OrderNumber= '" + prevOrderNumber + "' and wasForwarded= 0;";
                                dataAccess eCOrders2 = new dataAccess("eCOrders2");
                                DataSet dtseCOrders2 = new DataSet();
                                if (_machine == "SRV-ARM" || _machine == "SRV-BI01")
                                    dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_prod, tmpSQL, null);
                                else
                                    dtseCOrders2 = eCOrders2.QrySqlDatabase(conn_str_AUX, tmpSQL, null);
                                DataTable tbleCOrders2 = dtseCOrders2.Tables["eCOrders2"];
                                // Is the Order completed? (all wasForwarded = 1)
                                if (tbleCOrders2.Rows.Count == 0)
                                {
                                    // the Order is completed can set the isPendingForwarding to false
                                    tmpSQL = "UPDATE " + DB[_index] + ".dbo.eCommerceOrder SET isPendingForwarding= 0 where OrderNumber='" + prevOrderNumber + "';";
                                    _result = docInventst.nonQrySqlDatabase(conn0, tmpSQL, null, null);

                                    Logger.log(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated isPendingForwarding OrderNumber: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                                    Console.WriteLine(!String.IsNullOrEmpty(_result) ? "ERROR: " : "" + "Updated isPendingForwarding OrderNumber: " + prevOrderNumber + " result: " + (String.IsNullOrEmpty(_result) ? "OK" : _result));
                                }
                            }
                        }
                    }
                    if (ZagerOrderResult.success == "false" && ZagerOrderResult.error[0].Contains("We currently only have") && ZagerOrder.order_lines.Count > 1)
                    {
                        // This procedure is only for Out of Stock error on Zager and more than one Zager items
                        int _init = ZagerOrderResult.error[0].IndexOf("only have ") + 10;
                        int _end = ZagerOrderResult.error[0].IndexOf(" in stock");
                        int _qty = Convert.ToInt32(ZagerOrderResult.error[0].Substring(_init, _end - _init));

                        _init = ZagerOrderResult.error[0].IndexOf("Model ") + 6;
                        _end = ZagerOrderResult.error[0].IndexOf(". Please");
                        string _model = ZagerOrderResult.error[0].Substring(_init, _end - _init); // SupplierPrefix[_index] + 
                        int _stindex = ZagerOrder.order_lines.FindIndex(x => x.product_number.Contains(_model));
                        int _ordered = Convert.ToInt32(ZagerOrder.order_lines[_stindex].amount); // Extract the ordered Quantity to double check
                        ZagerOrder.order_lines.RemoveAt(_stindex); // Remove the out of stock item from the list
                        if (_qty > 0 && _ordered>_qty)
                        {
                            _result = "Changed quantity of Out of Stock item in OrderNumber: " + prevOrderNumber + " item: " + _model + " to " + _qty.ToString();
                            ZagerOrder.order_lines.Add(new ZagerConnection.OrderLine() { product_number = SupplierPrefix[_index].Length == 0 ? _model : _model.Replace(SupplierPrefix[_index], ""), amount = _qty.ToString() });
                        }
                        else
                        {
                            _result = "Removed Out of Stock item in OrderNumber: " + prevOrderNumber + " item: " + _model;
                        }
                        Logger.log(_result);
                        Console.WriteLine(_result);
                    }
                    else
                        _noerror = false;
                }
            }
        }
    }
}
