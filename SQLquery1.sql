use Merlin;

DECLARE @prefix varchar(10) = '%PEPEELCOJO%'; -- PEPEELCOJO
-- set @prefix = '%ZGT-%';

select a.ID,a.OrderNumber, b.ID as EntryID, a.Status, b.ItemLookupCode, b.SimpleProdLineNo, a.isPendingForwarding, b.wasForwarded
	, (b.QtyOrdered - b.QtyCancelled - b.QtyRefunded - b.QtyShipped) as RealQty
	, b.QtyOrdered, b.QtyCancelled, b.QtyRefunded, b.QtyShipped
	, c.City
	, c.Country
	, c.Region
	, c.PostCode
	, c.Street
	, c.Street2
	, c.Telephone
	, c.ContactEmail
	, c.FirstName
	, c.LastName
	, c.RegionID
	, 'UPS' as ShippingDesc
from eCommerceOrder a
inner join eCommerceOrderEntry b ON a.OrderNumber = b.OrderNumber
inner join eCommerceOrderAddress c ON a.ID = c.eCommerceOrderID
where a.isPendingForwarding= 1 and b.wasForwarded = 0
and b.ItemLookupCode LIKE @prefix and a.Status != 'closed' and a.Status!='complete' and a.Status!='canceled' 
and b.QtyOrdered>(b.QtyCancelled+b.QtyRefunded+b.QtyShipped)
order by a.OrderNumber;

-- The select below is for tests only when TCO has no ZGT items yet
--use InvictaAUX;
--select top 1 a.ID, '999000002' as OrderNumber, b.ItemLookupCode, b.SimpleProdLineNo, a.isPendingForwarding, b.wasForwarded, b.QtyOrdered, b.QtyCancelled, b.QtyRefunded, b.QtyShipped
--	, c.City
--	, c.Country
--	, c.Region
--	, c.PostCode
--	, c.Street
--	, c.Street2
--	, c.Telephone
--	, c.ContactEmail
--	, c.FirstName
--	, c.LastName
--	, c.RegionID
--from eCommerceOrder a
--inner join eCommerceOrderEntry b ON a.OrderNumber = b.OrderNumber
--inner join eCommerceOrderAddress c ON a.ID = c.eCommerceOrderID
--where a.isPendingForwarding= 0 and b.wasForwarded = 1
--and b.ItemLookupCode LIKE '%ZG-%'
--order by a.OrderNumber desc;

-- Below are test queries
--select top 1 * from merlin.dbo.eCommerceOrder where OrderNumber= '150201886' ;
--select top 1 * from merlin.dbo.eCommerceOrderEntry where OrderNumber= '150201886';
--select top 1 * from merlin.dbo.eCommerceOrderAddress where eCommerceOrderID= 26695;

--select b.ItemLookupCode, a.isPendingForwarding, b.wasForwarded, a.* from eCommerceOrder a
--inner join eCommerceOrderEntry b ON a.OrderNumber = b.OrderNumber
--where a.isPendingForwarding= 0 and b.wasForwarded = 1
--and b.ItemLookupCode LIKE '%ZG-%';

-- select top 1000 * from eCommerceOrderEntry where ordernumber='50152568'
-- select top 1000 * from eCommerceOrderAddress where eCommerceOrderID= '580604'

-- select top 1000 * from eCommerceOrderEntry where ItemLookupCode like '%ZGT-%' order by ordernumber desc --= '580604'

-- select * from DataLogJSON where PayloadType= 6