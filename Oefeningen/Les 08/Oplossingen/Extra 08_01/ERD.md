# ERD

- **Leverancier ── Artikel (1 : 0..*)**: één leverancier levert nul, één of meerdere artikelen. Een artikel komt van exact één leverancier.

## Aantal query's

`GET api/leverancier/details` met 4 leveranciers:

- zonder `Include`: 5 query's, 1 voor de leveranciers en 1 per leverancier
- met `Include`: 1 query
