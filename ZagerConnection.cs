using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DropShipperForwarder
{
    class ZagerConnection 
    {
         public class OrderLine
        {
            public string product_number { get; set; }
            public string amount { get; set; }
        }

        public class ZagerOrderComplete
        {
            public string purchase_order_number { get; set; }
            public List<OrderLine> order_lines { get; set; }
            public string shipping_method { get; set; }
            //public string customer_company { get; set; }
            //public string customer_email { get; set; }
            //public string customer_firstname { get; set; }
            //public string customer_lastname { get; set; }
            //public string customer_billing_address { get; set; }
            //public string customer_billing_postal { get; set; }
            //public string customer_billing_city { get; set; }
            //public string customer_billing_country { get; set; }
            //public string customer_billing_state { get; set; }
            public string customer_delivery_name { get; set; }
            public string customer_delivery_address { get; set; }
            public string customer_delivery_postal { get; set; }
            public string customer_delivery_city { get; set; }
            public string customer_delivery_country { get; set; }
            public string customer_delivery_state { get; set; }
        }

        public class ZagerOrderResult
        {
            public string success { get; set; }
            public List<string> error { get; set; }
        }

    }
}
