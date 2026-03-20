use InvictaAUX;


DECLARE @prefix varchar(10) = '%PEPEELCOJO%'; -- PEPEELCOJO
-- set @prefix = '%ZG-%';

--declare @consSupplierID int = 0;
--declare @reportInstance varchar(50);
--declare @orderMailSubj varchar(1000);
--declare @varExtensionSettings varchar(max);
--declare @consNo int;
--declare @consNumberPrefix varchar(50);
--declare @supplierDesc varchar(500);

--	select top 1 @consSupplierID = a.ID, @reportInstance = b.ReportInstance, @consNumberPrefix = a.consNumberPrefix, @supplierDesc = a.[Description]
--	from NAV.CustomData.dbo.ConsignmentSupplier a left join NAV.CustomData.dbo.ConsignmentSupplierGroup b on a.consSupplierGroupID = b.ID 
--	where b.ID is not null and a.Code = 'ZAGER' order by a.ID;

-- select @consSupplierID, @reportInstance, @consNumberPrefix, @supplierDesc;

SELECT aa.ID, aa.OrderNumber, 0 as EntryID, a.ItemLookupCode, a.ConsignmentSupplierID as SimpleProdLineNo, aa.isPendingForwarding,  1 as wasForwarded
	, dd.status
	, dd.state
	, bb.qty_ordered as RealQty
	, bb.qty_ordered as QtyOrdered
	, bb.qty_canceled  as QtyCancelled, bb.qty_refunded as QtyRefunded, bb.qty_shipped as QtyShipped
	, cc.City
	, case when cc.Country = 'PR' then 'US' else cc.Country end as Country
	, cc.Region
	, cc.PostCode
	, cc.Street
	, cc.Street2
	, cc.Telephone
	, cc.ContactEmail
	, cc.FirstName
	, cc.LastName
	, cc.RegionID
	--, ISNULL(dd.shipping_description,ee.shipping_description) as ShippingDescription -- NOTE: comment this, only for test
	, case when InvictaAUX.dbo.fnRemoveNonAlphaNumericCharacters(cc.Street+cc.Street2) LIKE '%POBOX%' or (left (cc.Street,2) = 'HC' and cc.Region = 'Puerto Rico') then 'USA MAIL'
		else case when ISNULL(dd.shipping_description,'') LIKE '%Next Day%' then 'UPSRED' 
		else case when ISNULL(dd.shipping_description,'') LIKE '%Two-Day%' then 'UPSBLUE'  
		else case when (cc.Region = 'Puerto Rico' or cc.Country = 'PR' ) and a.Quantity <= 9 then 'USA PRIO'
		else case when (cc.Region = 'Puerto Rico' or cc.Country = 'PR') and a.Quantity >= 10 then 'DHL'
		else case when (cc.Region = 'Alaska' or cc.Region = 'Hawaii') and a.Quantity <= 10 then 'USA PRIO'
		else case when (cc.Region = 'Alaska' or cc.Region = 'Hawaii') and a.Quantity >= 11 then 'DHL'
		else case when a.Quantity <= 4 then 'UPS' -- 'UPSSP'
		else 'UPS' end end end end end end end end as ShippingDesc
--SELECT a.*, c.ID as consSupplierID 
FROM InvictaAUX.dbo.eCommerceOrder aa -- ON cast(a.OrderNo as varchar(20)) = cast(aa.OrderNumber as varchar(20))
INNER JOIN (select distinct increment_id from invictaAUX.dbo.tmp_fixOldZager) aaa ON cast(aaa.increment_id as varchar(20)) = cast(aa.OrderNumber as varchar(20))
INNER JOIN (select a.OrderNo, a.ItemLookupCode, max(a.eCommerceOrderEntryID) as eCommerceOrderEntryID, max(b.ConsignmentSupplierID) as ConsignmentSupplierID, sum(a.Quantity) as Quantity 
			from InvictaAUX.dbo.eCommerceFulfillment a 
			LEFT JOIN NAV.CustomData.dbo.ConsignmentBatch b on a.ConsBatchID = b.ID 
			LEFT JOIN NAV.CustomData.dbo.ConsignmentSupplier c ON b.ConsignmentSupplierID = c.ID
			WHERE a.[Location] = 'E-CONS01'  AND c.Code = 'ZAGER' AND a.Status!= 10 
				-- AND a.isConsOrdered = 0 -- NOTE: uncomment this for production
				--and a.DateCreated >= '2022-05-08'  -- NOTE: comment this for production, only for tests
				group by a.OrderNo, a.ItemLookupCode) as a ON cast(a.OrderNo as varchar(20)) = cast(aa.OrderNumber as varchar(20)) -- and (bb.ItemLookupCode='ZG-'+a.ItemLookupCode or bb.ItemLookupCode=a.ItemLookupCode)  
--INNER JOIN eCommerceOrderEntry bb ON cast(aa.OrderNumber as varchar(20)) = cast(bb.OrderNumber as varchar(20)) and bb.ID = a.eCommerceOrderEntryID
INNER join InvictaAUX.dbo.eCommerceOrderAddress cc ON aa.ID = cc.eCommerceOrderID
left join PBI.InvictaAUX.dbo.mage_sales_order dd ON aa.OrderNumber = dd.increment_id
left JOIN PBI.InvictaAUX.dbo.mage_sales_order_item bb ON dd.entity_id = bb.order_id and bb.sku LIKE '%' + a.ItemLookupCode 
--left join (select increment_id, shipping_description from openquery(MAGE_IS, 'select * FROM sales_order where updated_at >= DATE_ADD(CURDATE(),INTERVAL -1 DAY)')) ee ON  aa.OrderNumber = ee.increment_id
-- WHERE aa.isPendingForwarding= 1 and bb.wasForwarded = 0 
WHERE dd.Status != 'closed' and dd.Status!='complete' and dd.Status!='canceled'  -- bb.ItemLookupCode LIKE @prefix and dd.Status = 'processing' and dd.state = 'processing' --
-- and aa.OrderNumber IN ('1006419049') -- ,'1006468051','1006496314'
--and aa.OrderNumber NOT IN ('1006903697','1006906796')
and bb.qty_ordered-bb.qty_canceled-bb.qty_shipped-bb.qty_refunded > 0
order by aa.OrderNumber;

-- CODE TO CREATE tmp_fixOldZager (use BEFORE the code above and comment after finish)
--IF OBJECT_ID(N'InvictaAUX.dbo.tmp_fixOldZager') IS NOT NULL
--BEGIN
--DROP TABLE InvictaAUX.dbo.tmp_fixOldZager
--END

--select 
--	  a.[increment_id]
--      ,a.[state]
--      ,a.[status]
--      ,a.[created_at]
--      ,a.[updated_at]
--      ,b.[item_id]
--      ,b.[parent_item_id]
--      ,b.[product_id]
--      ,b.[product_type]
--      ,b.[sku]
--      ,b.[name]
--      ,b.[qty_ordered]
--      ,b.[qty_canceled]
--      ,b.[qty_invoiced]
--      ,b.[qty_refunded]
--      ,b.[qty_shipped]
--	  ,k.responseString
----into invictaAUX.dbo.tmp_fixOldZager
--from PBI.InvictaAUX.dbo.mage_sales_order a
--	inner join PBI.InvictaAUX.dbo.mage_sales_order_item b ON a.entity_id = b.order_id and left (b.sku,3) = 'zg-' and b.product_type = 'simple'
--	left join InvictaAUX.dbo.DataLogJSON k ON k.PayloadType = 6 and k.JSON LIKE '%'+ a.increment_id + '%' and k.JSON LIKE '%'+ case when left(b.sku,3) = 'zg-' then SUBSTRING(b.sku,4,len(b.sku)-3) else b.sku end + '%'
--		and k.responseString LIKE '%We currently only have%'
--where a.created_at between '2022/05/01 00:00:00' and '2022/05/31 23:59:59' 
--	and  a.Status != 'closed' and a.Status!='complete' and a.Status!='canceled'
--	and k.responseString is not NULL


------ TEST AREA BELOW -----

--UPDATE invictaAUX.dbo.eCommerceFulfillment SET isConsOrdered= 6467 where [Location] = 'E-CONS01'  AND Status!= 10 AND OrderNo='1006907335' and ItemLookupCode='14999'

--select * from  invictaAUX.dbo.eCommerceFulfillment where [Location] = 'E-CONS01'  AND Status!= 10 AND OrderNo='1006907335' and ItemLookupCode='29945'

--select top 1000 * from invictaaux.dbo.ecommercefulfillment

--select distinct increment_id from invictaAUX.dbo._tmp_fixOldZager

--select * from PBI.InvictaAUX.dbo.mage_sales_order where shipping_description LIKE '%2nd Day Shipping%'  order by created_at desc -- and created_at >= '2022-01-01'

--select * from PBI.InvictaAUX.dbo.mage_sales_order where shipping_description LIKE '%Next Day Shipping%'  order by created_at desc -- and created_at >= '2022-01-01'

-- select top 1000 * from PBI.InvictaAUX.dbo.mage_sales_order where increment_id = '1006511543' --Street LIKE '%box%' -- created_at >= '2022-01-01'  -- order by created_at  -- 

--select * from InvictaAUX.dbo.eCommerceOrderAddress where Region = 'Puerto Rico' -- Street LIKE '%alaska%' --increment_id = '1006511543' --Street LIKE '%box%' 

--select distinct increment_id, shipping_description from PBI.InvictaAUX.dbo.mage_sales_order where created_at >= '2022-05-08' and left (sku,3) = 'ZG-' 

--select top 1000 * from PBI.InvictaAUX.dbo.mage_sales_order where increment_id = '1006902869'
--select top 1000 * from PBI.InvictaAUX.dbo.mage_sales_order_item where order_id = 1125667 -- where created_at >= '2022-05-08' and left (sku,3) = 'ZG-' 

--select * from openquery(MAGE_IS, 'select * FROM sales_order where increment_id = ''1006511543''') -- where updated_at >= DATE_ADD(CURDATE(),INTERVAL -1 DAY)

--select * from InvictaAUX.dbo.eCommerceOrder where OrderNumber IN ('1006419049'); -- ,'1006468051','1006496314')
--select * from eCommerceOrderEntry where OrderNumber= '1006263643' ;
--------select * from eCommerceOrderAddress where eCommerceOrderID= 483985 ;
--------select top 100 * from eCommerceOrderAddress where Street LIKE '%PO BOX%'
--select TOP 1000 * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo IN ('1006419049') ;
--select TOP 1000 * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo = '1006419049' and location = 'E-CONS01';

--select TOP 1000 * from InvictaAUX.dbo.eCommerceConsignmentOrder where OrderNo = '1006419049' ;

--select * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo = '1006918125' ;

--update eCommerceOrder set isPendingForwarding=1 where OrderNumber= '1006263643' ;
--update eCommerceOrderEntry set wasForwarded= 0 where OrderNumber= '1006263643' ;
--update InvictaAUX.dbo.eCommerceFulfillment set isConsOrdered= 1008729 where OrderNo IN ('1006927188') and [Location] = 'E-CONS01' ;

--select top 1 * from InvictaAUX.dbo.DataLogJSON where JSON like '%1006226409%' order by ID desc
--select top 1000 * from InvictaAUX.dbo.DataLogJSON  where PayloadType = 6  order by ID desc where JSON like '%1006228365%'
---- select TOP 1000 * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo IN ('1006163852') and ItemLookupCode='32188'
---- update InvictaAUX.dbo.eCommerceFulfillment SET isConsOrdered= 0 where OrderNo IN ('1006236219') and ItemLookupCode='33749'
-- select top 100 * from DataLogJSON order by ID desc

-- WARNING To find and repair a Zager product in a given order even if was sent or not
-- use the inner select to test the shit first
--update ful SET ful.isConsOrdered = 0
--FROM InvictaAUX.dbo.eCommerceFulfillment ful
--INNER JOIN (
--select a.OrderNo, a.ItemLookupCode, max(a.ID) as ID, max(a.Status) as Status, max(isConsordered) as isConsOrdered, max(a.eCommerceOrderEntryID) as eCommerceOrderEntryID, max(b.ConsignmentSupplierID) as ConsignmentSupplierID, sum(a.Quantity) as Quantity, max(c.Code) as Code, max(Location) as Location 
--			from InvictaAUX.dbo.eCommerceFulfillment a 
--			LEFT JOIN NAV.CustomData.dbo.ConsignmentBatch b on a.ConsBatchID = b.ID 
--			LEFT JOIN NAV.CustomData.dbo.ConsignmentSupplier c ON b.ConsignmentSupplierID = c.ID
--			WHERE  a.OrderNo = '1006226996' and a.[Location] = 'E-CONS01' AND c.Code = 'ZAGER' -- and a.ItemLookupCode != '12508'
--				-- a.[Location] = 'E-CONS01' AND c.Code = 'ZAGER'
--			group by a.OrderNo, a.ItemLookupCode
--			) as t ON ful.OrderNo = t.OrderNo and ful.ItemLookupCode = t.ItemLookupCode
--			---- a.[Location] = 'E-CONS01' AND a.isConsOrdered = 0 AND c.Code = 'ZAGER' and

--			select top 1000 * from InvictaAUX.dbo.eCommerceConsignmentOrder

-- select top 1000 * from NAV.CustomData.dbo.ConsignmentSupplier

select top 1000 * from InvictaAUX.dbo.eCommerceOrderEntry

-- select * from InvictaAUX.dbo.DataLogJSON where PayloadType = 6 and AddedDate > '2022-06-13 23:59:59'

--1006960111
