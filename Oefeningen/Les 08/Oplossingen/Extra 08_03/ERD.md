# ERD

- **Bestelling ── Bestellijn (1 : 0..*)**: één bestelling heeft nul, één of meerdere bestellijnen. Een bestellijn hoort bij exact één bestelling.

## Aantal query's

`GET api/bestelling/klant/An Vermeulen`, met twee bestellingen:

- zonder `Include`: 3 query's, 1 voor de bestellingen en 1 per bestelling
- met `Include`: 1 query
