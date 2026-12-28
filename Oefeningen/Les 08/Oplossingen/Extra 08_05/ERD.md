# ERD

- **Fiets ── FietsAccessoire (1 : 0..*)**: één fiets heeft nul, één of meerdere koppelingen. Een koppeling hoort bij exact één fiets.
- **Accessoire ── FietsAccessoire (1 : 0..*)**: één accessoire heeft nul, één of meerdere koppelingen. Een koppeling hoort bij exact één accessoire.

`Verhuring` staat los: ze bewaart enkel het nummer van de fiets, zonder relatie.

## Aantal query's

`GET fietsen/1/details`:

- zonder `Include`: 4 query's, 1 voor de fiets, 1 voor haar koppelingen en 1 per accessoire
- met `Include`: 1 query
