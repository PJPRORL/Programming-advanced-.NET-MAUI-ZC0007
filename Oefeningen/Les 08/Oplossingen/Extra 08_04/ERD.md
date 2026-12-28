# ERD

- **Verblijf ── Dier (1 : 0..*)**: in één verblijf wonen nul, één of meerdere dieren. Een dier woont in exact één verblijf.

## Aantal query's

`GET verblijven/details` met 5 verblijven:

- zonder `Include`: 6 query's, 1 voor de verblijven en 1 per verblijf
- met `Include`: 1 query
