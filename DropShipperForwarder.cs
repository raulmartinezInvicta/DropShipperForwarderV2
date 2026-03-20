using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace DropShipperForwarder
{ 

//public class MagentoStockFix
//{
//    public Root Returns { get; set; }
//}

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class Item
    {
        public string sku { get; set; }
        public string source_code { get; set; }
        public int quantity { get; set; }
        public int status { get; set; }
    }

    public class Filter
    {
        public string field { get; set; }
        public string value { get; set; }
        public string condition_type { get; set; }
    }

    public class FilterGroup
    {
        public List<Filter> filters { get; set; }
    }

    public class SearchCriteria
    {
        public List<FilterGroup> filter_groups { get; set; }
    }

    public class Sku
    {
        public List<Item> items { get; set; }
        public SearchCriteria search_criteria { get; set; }
        public int total_count { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class SourceItem
    {
        public string sku { get; set; }
        public string source_code { get; set; }
        public int quantity { get; set; }
        public int status { get; set; }
    }

    public class Root2
    {
        public List<SourceItem> sourceItems { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class Item2
    {
        public int order_item_id { get; set; }
        public int qty { get; set; }
    }

    public class Track
    {
        public string track_number { get; set; }
        public string title { get; set; }
        public string carrier_code { get; set; }
    }

    public class Shipment
    {
        public List<Item2> items { get; set; }
        public bool notify { get; set; }
        //public List<Track> tracks { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class ConfigurableItemOption
    {
        public string option_id { get; set; }
        public int option_value { get; set; }
    }

    public class ExtensionAttributes
    {
        public List<ConfigurableItemOption> configurable_item_options { get; set; }
        public List<ShippingAssignment> shipping_assignments { get; set; }
        public List<PaymentAdditionalInfo> payment_additional_info { get; set; }
        public List<object> applied_taxes { get; set; }
        public List<object> item_applied_taxes { get; set; }
    }

    public class ProductOption
    {
        public ExtensionAttributes extension_attributes { get; set; }
    }

    public class ParentItem
    {
        public double amount_refunded { get; set; }
        public string applied_rule_ids { get; set; }
        public double base_amount_refunded { get; set; }
        public double base_cost { get; set; }
        public double base_discount_amount { get; set; }
        public double base_discount_invoiced { get; set; }
        public double base_discount_tax_compensation_amount { get; set; }
        public double base_discount_tax_compensation_invoiced { get; set; }
        public double base_original_price { get; set; }
        public double base_price { get; set; }
        public double base_price_incl_tax { get; set; }
        public double base_row_invoiced { get; set; }
        public double base_row_total { get; set; }
        public double base_row_total_incl_tax { get; set; }
        public double base_tax_amount { get; set; }
        public double base_tax_invoiced { get; set; }
        public string created_at { get; set; }
        public double discount_amount { get; set; }
        public double discount_invoiced { get; set; }
        public int discount_percent { get; set; }
        public int free_shipping { get; set; }
        public double discount_tax_compensation_amount { get; set; }
        public double discount_tax_compensation_invoiced { get; set; }
        public int is_qty_decimal { get; set; }
        public int is_virtual { get; set; }
        public int item_id { get; set; }
        public string name { get; set; }
        public int no_discount { get; set; }
        public int order_id { get; set; }
        public double original_price { get; set; }
        public double price { get; set; }
        public double price_incl_tax { get; set; }
        public int product_id { get; set; }
        public string product_type { get; set; }
        public int qty_canceled { get; set; }
        public int qty_invoiced { get; set; }
        public int qty_ordered { get; set; }
        public int qty_refunded { get; set; }
        public int qty_shipped { get; set; }
        public int quote_item_id { get; set; }
        public double row_invoiced { get; set; }
        public double row_total { get; set; }
        public double row_total_incl_tax { get; set; }
        public double row_weight { get; set; }
        public string sku { get; set; }
        public int store_id { get; set; }
        public double tax_amount { get; set; }
        public double tax_invoiced { get; set; }
        public double tax_percent { get; set; }
        public string updated_at { get; set; }
        public string weee_tax_applied { get; set; }
        public double weight { get; set; }
        public ProductOption product_option { get; set; }
    }

    public class Item3
    {
        public double amount_refunded { get; set; }
        public string applied_rule_ids { get; set; }
        public double base_amount_refunded { get; set; }
        public double base_cost { get; set; }
        public double base_discount_amount { get; set; }
        public double base_discount_invoiced { get; set; }
        public double base_discount_tax_compensation_amount { get; set; }
        public double base_discount_tax_compensation_invoiced { get; set; }
        public double base_original_price { get; set; }
        public double base_price { get; set; }
        public double base_price_incl_tax { get; set; }
        public double base_row_invoiced { get; set; }
        public double base_row_total { get; set; }
        public double base_row_total_incl_tax { get; set; }
        public double base_tax_amount { get; set; }
        public double base_tax_invoiced { get; set; }
        public string created_at { get; set; }
        public double discount_amount { get; set; }
        public double discount_invoiced { get; set; }
        public int discount_percent { get; set; }
        public int free_shipping { get; set; }
        public double discount_tax_compensation_amount { get; set; }
        public double discount_tax_compensation_invoiced { get; set; }
        public int is_qty_decimal { get; set; }
        public int is_virtual { get; set; }
        public int item_id { get; set; }
        public string name { get; set; }
        public int no_discount { get; set; }
        public int order_id { get; set; }
        public double original_price { get; set; }
        public double price { get; set; }
        public double price_incl_tax { get; set; }
        public int product_id { get; set; }
        public string product_type { get; set; }
        public int qty_canceled { get; set; }
        public int qty_invoiced { get; set; }
        public int qty_ordered { get; set; }
        public int qty_refunded { get; set; }
        public int qty_shipped { get; set; }
        public int quote_item_id { get; set; }
        public double row_invoiced { get; set; }
        public double row_total { get; set; }
        public double row_total_incl_tax { get; set; }
        public double row_weight { get; set; }
        public string sku { get; set; }
        public int store_id { get; set; }
        public double tax_amount { get; set; }
        public double tax_invoiced { get; set; }
        public double tax_percent { get; set; }
        public string updated_at { get; set; }
        public string weee_tax_applied { get; set; }
        public double weight { get; set; }
        public ProductOption product_option { get; set; }
        public int? parent_item_id { get; set; }
        public ParentItem parent_item { get; set; }
    }

    public class BillingAddress
    {
        public string address_type { get; set; }
        public string city { get; set; }
        public string country_id { get; set; }
        public string email { get; set; }
        public int entity_id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public int parent_id { get; set; }
        public string postcode { get; set; }
        public string region { get; set; }
        public string region_code { get; set; }
        public int region_id { get; set; }
        public List<string> street { get; set; }
        public string telephone { get; set; }
    }

    public class Payment
    {
        public object account_status { get; set; }
        public List<string> additional_information { get; set; }
        public double amount_ordered { get; set; }
        public double amount_paid { get; set; }
        public double base_amount_ordered { get; set; }
        public double base_amount_paid { get; set; }
        public double base_shipping_amount { get; set; }
        public double base_shipping_captured { get; set; }
        public string cc_exp_year { get; set; }
        public string cc_last4 { get; set; }
        public string cc_ss_start_month { get; set; }
        public string cc_ss_start_year { get; set; }
        public string cc_type { get; set; }
        public int entity_id { get; set; }
        public string last_trans_id { get; set; }
        public string method { get; set; }
        public int parent_id { get; set; }
        public double shipping_amount { get; set; }
        public int shipping_captured { get; set; }
    }

    public class StatusHistory
    {
        public string comment { get; set; }
        public string created_at { get; set; }
        public int entity_id { get; set; }
        public string entity_name { get; set; }
        public int? is_customer_notified { get; set; }
        public int is_visible_on_front { get; set; }
        public int parent_id { get; set; }
        public string status { get; set; }
    }

    public class Address
    {
        public string address_type { get; set; }
        public string city { get; set; }
        public string country_id { get; set; }
        public string email { get; set; }
        public int entity_id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public int parent_id { get; set; }
        public string postcode { get; set; }
        public string region { get; set; }
        public string region_code { get; set; }
        public int region_id { get; set; }
        public List<string> street { get; set; }
        public string telephone { get; set; }
    }

    public class Total
    {
        public double base_shipping_amount { get; set; }
        public double base_shipping_discount_amount { get; set; }
        public double base_shipping_discount_tax_compensation_amnt { get; set; }
        public double base_shipping_incl_tax { get; set; }
        public double base_shipping_invoiced { get; set; }
        public double base_shipping_tax_amount { get; set; }
        public double shipping_amount { get; set; }
        public double shipping_discount_amount { get; set; }
        public double shipping_discount_tax_compensation_amount { get; set; }
        public double shipping_incl_tax { get; set; }
        public double shipping_invoiced { get; set; }
        public double shipping_tax_amount { get; set; }
    }

    public class Shipping
    {
        public Address address { get; set; }
        public string method { get; set; }
        public Total total { get; set; }
    }

    public class ShippingAssignment
    {
        public Shipping shipping { get; set; }
        public List<Item3> items { get; set; }
    }

    public class PaymentAdditionalInfo
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class OrderDetail
    {
        public string applied_rule_ids { get; set; }
        public string base_currency_code { get; set; }
        public double base_discount_amount { get; set; }
        public double base_discount_invoiced { get; set; }
        public double base_grand_total { get; set; }
        public double base_discount_tax_compensation_amount { get; set; }
        public double base_discount_tax_compensation_invoiced { get; set; }
        public double base_shipping_amount { get; set; }
        public double base_shipping_discount_amount { get; set; }
        public double base_shipping_discount_tax_compensation_amnt { get; set; }
        public double base_shipping_incl_tax { get; set; }
        public double base_shipping_invoiced { get; set; }
        public double base_shipping_tax_amount { get; set; }
        public double base_subtotal { get; set; }
        public double base_subtotal_incl_tax { get; set; }
        public double base_subtotal_invoiced { get; set; }
        public double base_tax_amount { get; set; }
        public double base_tax_invoiced { get; set; }
        public double base_total_due { get; set; }
        public double base_total_invoiced { get; set; }
        public double base_total_invoiced_cost { get; set; }
        public double base_total_paid { get; set; }
        public int base_to_global_rate { get; set; }
        public int base_to_order_rate { get; set; }
        public int billing_address_id { get; set; }
        public string coupon_code { get; set; }
        public string created_at { get; set; }
        public string customer_email { get; set; }
        public int customer_group_id { get; set; }
        public int customer_is_guest { get; set; }
        public int customer_note_notify { get; set; }
        public double discount_amount { get; set; }
        public string discount_description { get; set; }
        public double discount_invoiced { get; set; }
        public int email_sent { get; set; }
        public int entity_id { get; set; }
        public string global_currency_code { get; set; }
        public double grand_total { get; set; }
        public double discount_tax_compensation_amount { get; set; }
        public double discount_tax_compensation_invoiced { get; set; }
        public string increment_id { get; set; }
        public int is_virtual { get; set; }
        public string order_currency_code { get; set; }
        public string protect_code { get; set; }
        public int quote_id { get; set; }
        public string remote_ip { get; set; }
        public double shipping_amount { get; set; }
        public string shipping_description { get; set; }
        public double shipping_discount_amount { get; set; }
        public double shipping_discount_tax_compensation_amount { get; set; }
        public double shipping_incl_tax { get; set; }
        public double shipping_invoiced { get; set; }
        public double shipping_tax_amount { get; set; }
        public string state { get; set; }
        public string status { get; set; }
        public string store_currency_code { get; set; }
        public int store_id { get; set; }
        public string store_name { get; set; }
        public int store_to_base_rate { get; set; }
        public int store_to_order_rate { get; set; }
        public double subtotal { get; set; }
        public double subtotal_incl_tax { get; set; }
        public double subtotal_invoiced { get; set; }
        public double tax_amount { get; set; }
        public double tax_invoiced { get; set; }
        public double total_due { get; set; }
        public double total_invoiced { get; set; }
        public int total_item_count { get; set; }
        public double total_paid { get; set; }
        public int total_qty_ordered { get; set; }
        public string updated_at { get; set; }
        public double weight { get; set; }
        public List<Item3> items { get; set; }
        //public BillingAddress billing_address { get; set; }
        //public Payment payment { get; set; }
        //public List<StatusHistory> status_histories { get; set; }
        //public ExtensionAttributes extension_attributes { get; set; }
    }

    public class Filter3
    {
        public string field { get; set; }
        public string value { get; set; }
        public string condition_type { get; set; }
    }

    public class FilterGroup3
    {
        public List<Filter3> filters { get; set; }
    }

    public class SearchCriteria3
    {
        public List<FilterGroup3> filter_groups { get; set; }
    }

    public class Order
    {
        public List<OrderDetail> items { get; set; }
        //public SearchCriteria3 search_criteria { get; set; }
        //public int total_count { get; set; }
    }
}
