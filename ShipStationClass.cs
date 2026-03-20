using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DropShipperForwarder
{
    class ShipStationClass
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<ShipStationOrder>(myJsonResponse); 
        public class BillTo
        {
            public string name { get; set; }
            public object company { get; set; }
            public object street1 { get; set; }
            public object street2 { get; set; }
            public object street3 { get; set; }
            public object city { get; set; }
            public object state { get; set; }
            public object postalCode { get; set; }
            public object country { get; set; }
            public object phone { get; set; }
            public object residential { get; set; }
        }

        public class ShipTo
        {
            public string name { get; set; }
            public string company { get; set; }
            public string street1 { get; set; }
            public string street2 { get; set; }
            public object street3 { get; set; }
            public string city { get; set; }
            public string state { get; set; }
            public string postalCode { get; set; }
            public string country { get; set; }
            public string phone { get; set; }
            public bool residential { get; set; }
        }

        public class Weight
        {
            public int value { get; set; }
            public string units { get; set; }
        }

        public class Option
        {
            public string name { get; set; }
            public string value { get; set; }
        }

        public class Item
        {
            public string lineItemKey { get; set; }
            public string sku { get; set; }
            public string name { get; set; }
            public object imageUrl { get; set; }
            public Weight weight { get; set; }
            public int quantity { get; set; }
            public double unitPrice { get; set; }
            public double? taxAmount { get; set; }
            public int? shippingAmount { get; set; }
            public string warehouseLocation { get; set; }
            public List<Option> options { get; set; }
            public int productId { get; set; }
            public string fulfillmentSku { get; set; }
            public bool adjustment { get; set; }
            public string upc { get; set; }
        }

        public class Dimensions
        {
            public string units { get; set; }
            public int length { get; set; }
            public int width { get; set; }
            public int height { get; set; }
        }

        public class InsuranceOptions
        {
            public string provider { get; set; }
            public bool insureShipment { get; set; }
            public int insuredValue { get; set; }
        }

        public class InternationalOptions
        {
            public object contents { get; set; }
            public object customsItems { get; set; }
        }

        public class AdvancedOptions
        {
            public int warehouseId { get; set; }
            public bool nonMachinable { get; set; }
            public bool saturdayDelivery { get; set; }
            public bool containsAlcohol { get; set; }
            public bool mergedOrSplit { get; set; }
            public List<object> mergedIds { get; set; }
            public object parentId { get; set; }
            public int storeId { get; set; }
            public string customField1 { get; set; }
            public string customField2 { get; set; }
            public string customField3 { get; set; }
            public string source { get; set; }
            public object billToParty { get; set; }
            public object billToAccount { get; set; }
            public object billToPostalCode { get; set; }
            public object billToCountryCode { get; set; }
        }

        public class ShipStationOrder
        {
            public string orderNumber { get; set; }
            public string orderKey { get; set; }
            public DateTime orderDate { get; set; }
            public DateTime paymentDate { get; set; }
            public DateTime shipByDate { get; set; }
            public string orderStatus { get; set; }
            public int customerId { get; set; }
            public string customerUsername { get; set; }
            public string customerEmail { get; set; }
            public BillTo billTo { get; set; }
            public ShipTo shipTo { get; set; }
            public List<Item> items { get; set; }
            public double amountPaid { get; set; }
            public int taxAmount { get; set; }
            public int shippingAmount { get; set; }
            public string customerNotes { get; set; }
            public string internalNotes { get; set; }
            public bool gift { get; set; }
            public string giftMessage { get; set; }
            public string paymentMethod { get; set; }
            public string requestedShippingService { get; set; }
            public string carrierCode { get; set; }
            public string serviceCode { get; set; }
            public string packageCode { get; set; }
            public string confirmation { get; set; }
            public string shipDate { get; set; }
            public Weight weight { get; set; }
            public Dimensions dimensions { get; set; }
            public InsuranceOptions insuranceOptions { get; set; }
            public InternationalOptions internationalOptions { get; set; }
            public AdvancedOptions advancedOptions { get; set; }
            public List<int> tagIds { get; set; }
        }


    }
}
