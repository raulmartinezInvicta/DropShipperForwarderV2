using Utils;
using Newtonsoft.Json;
using System;
using System.Configuration;


namespace Utils
{
    class ShipStationConnection : httpConnection
    {
        public ShipStationConnection() : base("https://ssapi.shipstation.com/") { }
        public override bool AuthConnection() { return true; }

        public bool addNewOrder(ShipStationOrder ssOrder, out long ssOrderID)
        {
            // add the basic authentication header
            AddAuthRequestHeader(client, ConfigurationManager.AppSettings["ssKey"], ConfigurationManager.AppSettings["ssSecret"]);

            string requestStr = "orders/createorder";
            string responseStr;
            ssOrderID = -1;

            // call the API method and get the response string to retrieve the OrderID from the newly created Shipstation order
            if (!callMethodAPI<ShipStationOrder>(requestStr, ssOrder, out responseStr, HTTP_Request_Type.POST)) return false;

            // deserialize the response string
            ShipStationOrder createdOrder = JsonConvert.DeserializeObject<ShipStationOrder>(responseStr);

            ssOrderID = createdOrder.orderId;

            // all went ok, so return true
            return true;
        }

        public bool getShippedOrders(string lastChkDate, out string createDateEnd, out ShipStationShipmentResponse responseObj)
        {
            // convert current date/time to PST as Shipstation servers work on PST
            TimeZoneInfo pstZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
            DateTime pstTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pstZone);

            createDateEnd = pstTime.ToString("yyyy-MM-ddTHH:mm:ss.fffffff");
            string createDateStart = lastChkDate;
            string ssStoreID = ConfigurationManager.AppSettings["ssStoreID"];

            // add the basic authentication header
            AddAuthRequestHeader(client, ConfigurationManager.AppSettings["ssKey"], ConfigurationManager.AppSettings["ssSecret"]);

            string requestStr = $"shipments?storeid={ ssStoreID }&createDateStart={ createDateStart }&createDateEnd={ createDateEnd }&includeShipmentItems=true&pageSize=500";
            
            // call the API method and get the response obj with the list of new shipments since the last check
            return (callMethodAPI<ShipStationShipmentResponse>(requestStr, out responseObj, HTTP_Request_Type.GET));
        }

    }
}
