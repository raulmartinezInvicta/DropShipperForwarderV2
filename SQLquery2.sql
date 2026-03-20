use Merlin;

DECLARE @prefix varchar(10) = '%CO-%'; -- PEPEELCOJO
set @prefix = '%CO-%';

select a.ID, a.OrderNumber, b.ID as EntryID, a.Status, b.ItemLookupCode, b.SimpleProdLineNo, a.isPendingForwarding, b.wasForwarded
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

		--SELECT dq.ID, r.ItemLookupCode, r.QtyOrdered as Quantity, isnull(sp.Cost,0) as Price, o.OrderNumber as OrderNo
		----, 'CB' + RIGHT('000' + CAST(l.ConsignmentBatchID AS VARCHAR(4)), 4) + ': ' + l.Remarks + ' (' + FORMAT(l.EffectiveDate, 'M/d/yy') + ')' as ConsBatchName
		--, d.FirstName, d.LastName, d.Street, d.City, isnull(cast(m.StateCode as varchar(20)), d.Region) as Region , d.Country, d.PostCode, d.Telephone, p.Method, p.ShippingAmount, o.ShippingDesc
		--, case when d.Country in ('CA', 'PR') or d.Region = 'Puerto Rico' then 'DHL' else (case when d.Country = 'US' then 'UPS' else 'Unknown' end) end as Carrier
		--, dq.DeliveryStatus --ROW_NUMBER() OVER (PARTITION BY r.OrderNumber ORDER BY (SELECT 1)) as ItemIdx
		--FROM Merlin.dbo.eCommerceOrderDeliveryQueue dq
		--LEFT JOIN Merlin.dbo.eCommerceOrderEntry r on r.ID = dq.eCommerceOrderEntryID
		--LEFT JOIN Merlin.dbo.eCommerceOrder o ON o.OrderNumber = r.OrderNumber
		--LEFT JOIN Merlin.dbo.eCommerceOrderAddress d on o.ID = d.eCommerceOrderID
		--LEFT JOIN Merlin.dbo.eCommerceOrderPayment p on o.ID = p.eCommerceOrderID
		--LEFT JOIN INvictaAUX.dbo.eCommerceRegionMapping m on d.Region = m.Region
		--LEFT JOIN Merlin.dbo.ShippersSupplier ss ON ss.ID = dq.ShipperSupplierID
		--LEFT JOIN Merlin.dbo.ShippersPrice sp ON r.ItemLookupCode = sp.ItemLookupCode -- and ss.ID = sp.ShippersSupplierID
		--WHERE r.ItemLookupCode LIKE '%CO-%' --and dq.DeliveryStatus = 0 -- or o.OrderNumber in ('050159575','050159587')
		--AND dq.ShipperSupplierID = 6; -- Ashford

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
--select top 1 * from merlin.dbo.eCommerceOrder where OrderNumber= '50152008' ;
--select top 1 * from merlin.dbo.eCommerceOrderEntry where OrderNumber= '50152008';
--select top 1 * from merlin.dbo.eCommerceOrderAddress where eCommerceOrderID= 26695;

--select b.ItemLookupCode, a.isPendingForwarding, b.wasForwarded, a.* from eCommerceOrder a
--inner join eCommerceOrderEntry b ON a.OrderNumber = b.OrderNumber
--where a.isPendingForwarding= 0 and b.wasForwarded = 1
--and b.ItemLookupCode LIKE '%ZG-%';

-- select top 1000 * from eCommerceOrderEntry where ordernumber='50152568'
-- select top 1000 * from eCommerceOrderAddress where eCommerceOrderID= '580604'

-- select top 1000 * from eCommerceOrderEntry where ItemLookupCode like '%ZGT-%' order by ordernumber desc --= '580604'

-- select * from DataLogJSON where PayloadType= 6