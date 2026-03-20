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
	, a.Quantity as RealQty
	, a.Quantity as QtyOrdered
	, 0  as QtyCancelled, 0 as QtyRefunded, 0 as QtyShipped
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
		else case when ISNULL(dd.shipping_description,ee.shipping_description) LIKE '%Next Day%' then 'UPSRED' 
		else case when ISNULL(dd.shipping_description,ee.shipping_description) LIKE '%Two-Day%' then 'UPSBLUE'  
		else case when (cc.Region = 'Puerto Rico' or cc.Country = 'PR' ) and a.Quantity <= 9 then 'USA PRIO'
		else case when (cc.Region = 'Puerto Rico' or cc.Country = 'PR') and a.Quantity >= 10 then 'DHL'
		else case when (cc.Region = 'Alaska' or cc.Region = 'Hawaii') and a.Quantity <= 10 then 'USA PRIO'
		else case when (cc.Region = 'Alaska' or cc.Region = 'Hawaii') and a.Quantity >= 11 then 'DHL'
		else case when a.Quantity <= 4 then 'UPSSP' -- 'UPSSP'
		else 'UPS' end end end end end end end end as ShippingDesc
	, isnull(f.JSON,'') as JSON
--SELECT a.*, c.ID as consSupplierID 
FROM InvictaAUX.dbo.eCommerceOrder aa -- ON cast(a.OrderNo as varchar(20)) = cast(aa.OrderNumber as varchar(20))
INNER JOIN (select a.OrderNo, a.ItemLookupCode, max(a.eCommerceOrderEntryID) as eCommerceOrderEntryID, max(b.ConsignmentSupplierID) as ConsignmentSupplierID, sum(a.Quantity) as Quantity 
			from InvictaAUX.dbo.eCommerceFulfillment a 
			LEFT JOIN NAV.CustomData.dbo.ConsignmentBatch b on a.ConsBatchID = b.ID 
			LEFT JOIN NAV.CustomData.dbo.ConsignmentSupplier c ON b.ConsignmentSupplierID = c.ID
			WHERE a.[Location] = 'E-CONS01'  AND c.Code = 'ZAGER' AND a.Status!= 10 
				AND a.isConsOrdered = 0 -- NOTE: uncomment this for production
				--and a.DateCreated >= '2022-05-08'  -- NOTE: comment this for production, only for tests
				group by a.OrderNo, a.ItemLookupCode) as a ON cast(a.OrderNo as varchar(20)) = cast(aa.OrderNumber as varchar(20)) -- and (bb.ItemLookupCode='ZG-'+a.ItemLookupCode or bb.ItemLookupCode=a.ItemLookupCode)  
--INNER JOIN eCommerceOrderEntry bb ON cast(aa.OrderNumber as varchar(20)) = cast(bb.OrderNumber as varchar(20)) and bb.ID = a.eCommerceOrderEntryID
INNER join InvictaAUX.dbo.eCommerceOrderAddress cc ON aa.ID = cc.eCommerceOrderID
left join  InvictaAUX.dbo.mage_sales_order dd ON aa.OrderNumber = dd.increment_id
left join (select increment_id, shipping_description from openquery(MAGE_IS, 'select * FROM sales_order where updated_at >= DATE_ADD(CURDATE(),INTERVAL -1 DAY)')) ee ON  aa.OrderNumber = ee.increment_id
left join (select distinct JSON from InvictaAUX.dbo.DataLogJSON where PayloadType= 6 and (responseString LIKE '%PO must be unique%' or responseString LIKE '%products % not found%')) f ON f.JSON LIKE '%' + cast(aa.OrderNumber as varchar(20)) + '%'
-- WHERE aa.isPendingForwarding= 1 and bb.wasForwarded = 0 
WHERE aa.Status != 'closed' and aa.Status!='complete' and aa.Status!='canceled' and aa.State!='closed' -- bb.ItemLookupCode LIKE @prefix and 
	and f.JSON is NULL -- if PO must be unique exists or the product is not found, discard
-- and aa.OrderNumber IN ('1006419049') -- ,'1006468051','1006496314'
order by aa.OrderNumber;


------ TEST AREA BELOW -----

--select top 100 * from NAV.CustomData.dbo.ConsignmentSupplier where ID = 2
--select top 100 * from NAV.CustomData.dbo.ConsignmentBatch where ID = 2734
--select top 1000 * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo = '1007774542'

--select top 1000 * from invictaaux.dbo.ecommercefulfillment where orderno IN ('1007589555','1007642835','1007656620','1007681205','1007692769','1007694868','1007774542','1007835430','1007845512') and Location = 'E-CONS01'
--select top 1000 * from invictaaux.dbo.eCommerceOrder where orderNumber IN ('1007589555','1007642835','1007656620','1007681205','1007692769','1007694868','1007774542','1007835430','1007845512') --and Location = 'E-CONS01'

--select * from  invictaaux.dbo.ecommercefulfillment where isConsOrdered > 4000000

--select * from  InvictaAUX.dbo.mage_sales_order where shipping_description LIKE '%2nd Day Shipping%'  order by created_at desc -- and created_at >= '2022-01-01'

--select * from  InvictaAUX.dbo.mage_sales_order where shipping_description LIKE '%Next Day Shipping%'  order by created_at desc -- and created_at >= '2022-01-01'

-- select top 1000 * from  InvictaAUX.dbo.mage_sales_order where increment_id = '1007589555' --Street LIKE '%box%' -- created_at >= '2022-01-01'  -- order by created_at  -- 

--select * from InvictaAUX.dbo.eCommerceOrderAddress where Region = 'Puerto Rico' -- Street LIKE '%alaska%' --increment_id = '1006511543' --Street LIKE '%box%' 

--select distinct increment_id, shipping_description from  InvictaAUX.dbo.mage_sales_order where created_at >= '2022-05-08' and left (sku,3) = 'ZG-' 

--select * from openquery(MAGE_IS, 'select * FROM sales_order where increment_id = ''1007774542''') -- where updated_at >= DATE_ADD(CURDATE(),INTERVAL -1 DAY)

--select * from InvictaAUX.dbo.eCommerceOrder where OrderNumber IN ('1006419049'); -- ,'1006468051','1006496314')
--select * from eCommerceOrderEntry where OrderNumber= '1006263643' ;
--------select * from eCommerceOrderAddress where eCommerceOrderID= 483985 ;
--------select top 100 * from eCommerceOrderAddress where Street LIKE '%PO BOX%'
--select TOP 1000 * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo IN ('1006419049') ;
--select TOP 1000 * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo = '1006419049' and location = 'E-CONS01';

--select TOP 1000 * from InvictaAUX.dbo.eCommerceConsignmentOrder where OrderNo = '1006419049' ;

--select * from InvictaAUX.dbo.eCommerceFulfillment where OrderNo = '1006927188' ;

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

-- select * from InvictaAUX.dbo.DataLogJSON where PayloadType = 6 and AddedDate > '2022-06-13 23:59:59'
