# ERD

- **Concert ── Ticket (1 : 0..*)**: één concert heeft nul, één of meerdere tickets. Een ticket hoort bij exact één concert.

## Aantal query's

`GET concerten/jaar/2026`, met twee concerten:

- zonder `Include`: 3 query's, 1 voor de concerten en 1 per concert
- met `Include`: 1 query
