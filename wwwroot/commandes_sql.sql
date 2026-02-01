/*
select "NomProduit", SUM("QuantiteProduit") as "TotalQuantite"
FROM "Details"
GROUP BY "NomProduit"
HAVING SUM("QuantiteProduit") > 5;
*/
/*
select * from "Details" where "NomProduit" = 'bourama';
*/

select * from "Details";