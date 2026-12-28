# ERD

- **Behuizing ── Compatibiliteit (1 : 0..*)**: één behuizing heeft nul, één of meerdere compatibiliteiten. Een compatibiliteit hoort bij exact één behuizing.
- **Ventilator ── Compatibiliteit (1 : 0..*)**: één ventilator heeft nul, één of meerdere compatibiliteiten. Een compatibiliteit hoort bij exact één ventilator.

`Wijziging` staat los: ze bewaart enkel het nummer van de ventilator, zonder relatie. Zo blijft de historiek bestaan als de ventilator verdwijnt.

## Aantal query's

`GET api/behuizing/1/details`:

- zonder `Include`: 4 query's, 1 voor de behuizing, 1 voor haar compatibiliteiten en 1 per ventilator
- met `Include`: 1 query
