using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DropShipperForwarder
{
    class APIcallValid
    {
        public class APIOrders
        {
            public string OrderNo { get; set; }
            public List<APIItem> APIitems { get; set; }
        }
        public class APIItem
        {
            public string sku { get; set; }
        }
        public class APIResult
        {
            public static bool APIresult;
            public List<APIOrders> APIorders { get; set; }

        }
        public class APICalls
        {
            public List<APIResult> APIresult { get; set; }

        }

    }
}
