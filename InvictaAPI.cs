using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DropShipperForwarder
{
    class InvictaAPI
    {
        // CancelItems myDeserializedClass = JsonConvert.DeserializeObject<CancelItems>(myJsonResponse); 
        public class CancelItem
        {
            public string itemNumber { get; set; }
            public int quantity { get; set; }
            public string reStockCode { get; set; }
        }

        public class CancelItems
        {
            public string orderNumber { get; set; }
            public string userName { get; set; }
            public string prefix { get; set; }
            public string reason { get; set; }
            public List<CancelItem> cancelItems { get; set; }
        }
    }
}
