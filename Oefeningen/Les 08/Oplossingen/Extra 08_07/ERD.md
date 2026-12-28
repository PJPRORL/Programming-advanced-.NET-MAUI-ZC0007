# ERD

- **Technieker ── Herstelling (1 : 0..*)**: één technieker heeft nul, één of meerdere herstellingen. Een herstelling heeft exact één technieker.
- **Herstelling ── HerstelOnderdeel (1 : 0..*)**: één herstelling heeft nul, één of meerdere herstelonderdelen. Een herstelonderdeel hoort bij exact één herstelling.
- **Onderdeel ── HerstelOnderdeel (1 : 0..*)**: één onderdeel komt in nul, één of meerdere herstelonderdelen voor. Een herstelonderdeel heeft exact één onderdeel.

## Aantal query's

`GET herstellingen/1/details`:

- zonder `Include`: 2 query's, 1 voor de herstelling en 1 voor de technieker
- met `Include`: 1 query
