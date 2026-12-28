# 10_07

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Write-DTO's en validatie, in examenstijl &nbsp;·&nbsp; Herstelplaats &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je write-DTO's, Data Annotations, eigen bedrijfsregels en DTO-mapping combineren voor het aanmaken en wijzigen van records, terwijl de client enkel kan bepalen wat hij mag bepalen. Zoals op het examen: één opgave, in de stijl van de schoolopgaven.

Je leert een regel nakijken die afhangt van andere records, met een uitzondering voor het record zelf, en een <code style="color:#f08c00;font-weight:600">404</code> laten voorgaan op een <code style="color:#f08c00;font-weight:600">400</code>.

## 

## Opdracht

De herstelplaats laat klanten voortaan zelf een herstelling aanmelden via een formulier, en techniekers voegen onderdelen toe aan een herstelling. Wat de klant niet mag bepalen, zoals de status, bepaalt de API. En een technieker heeft hoogstens twee openstaande herstellingen tegelijk.

Jouw taak is om de herstellingen te laten aanmaken en wijzigen met een write-DTO, en een endpoint te maken om onderdelen aan een herstelling toe te voegen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_07: een project `WebApi` met een generieke repository met `IModel`, `ExistsAsync` en `GetExistingIdsAsync`, een Unit of Work, en read-DTO's met Mapster voor `Technieker`, `Herstelling`, `Onderdeel` en `HerstelOnderdeel`. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_07.

Zoals in de schoolopgaven: routes zonder `api/`, in het meervoud, en een <code style="color:#f08c00;font-weight:600">404</code> zonder body.

---

### 2. Een herstelling aanmaken en wijzigen

Pas `HerstellingWriteDto` uit 09_07 aan: ze bevat voortaan uitsluitend `KlantNaam` (`string`), `Toestel` (`string`), `Probleem` (`string`), `Kostprijs` (`double`) en `TechniekerId` (`int`). De status bepaalt de client niet meer. De API accepteert en retourneert geen entiteiten rechtstreeks.

Gebruik Data Annotations:

- `KlantNaam` is verplicht en telt 2 tot en met 60 tekens;
- `Toestel` is verplicht en telt 2 tot en met 50 tekens;
- `Probleem` is verplicht en telt hoogstens 200 tekens;
- `Kostprijs` ligt tussen 0 en 2000;
- `TechniekerId` is positief.

De teksten bij een fout kies je zelf.

Voorzie in `HerstellingenController`:

| Methode en route | Gedrag |
| --- | --- |
| `POST /herstellingen` | Maakt bij geldige invoer een herstelling aan met status `Ontvangen`. Geeft status `201` met de read-DTO van de herstelling uit 09_07. |
| `PUT /herstellingen/{id}` | Werkt bij een bestaande herstelling de klantnaam, het toestel, het probleem, de kostprijs en de technieker bij. Geeft status `204`, of `404` als de herstelling niet bestaat. |

Een `status` of een `id` in de body mag niets veranderen: een nieuwe herstelling heeft altijd status `Ontvangen`, en een PUT verandert de status en het Id nooit.

Voer daarnaast handmatige validatie uit, met een fout in `ModelState` bij `TechniekerId`:

- de technieker bestaat;
- de technieker heeft nog geen twee openstaande herstellingen. Een herstelling staat open zolang haar status niet `Klaar` of `Afgehaald` is.

Bij een PUT mag de huidige technieker van de herstelling opnieuw gekozen worden, ook als hij al twee openstaande herstellingen heeft: de herstelling zelf telt dan niet als een nieuwe. Een andere technieker kan enkel als hij bestaat en minder dan twee openstaande herstellingen heeft.

Bij een mislukte validatie geeft de API status `400`, met `ValidationProblem()`, en verandert er niets.

---

### 3. Onderdelen toevoegen aan een herstelling

Gebruik `HerstelOnderdeelWriteDto` en `HerstelOnderdeelDto` uit 09_07: de eerste met uitsluitend `OnderdeelId` (`int`) en `Aantal` (`double`), de tweede met `Id` (`int`), `OnderdeelId` (`int`), `OnderdeelNaam` (`string`), `Aantal` (`double`) en `TotaalPrijs` (`decimal`).

Gebruik Data Annotations: `OnderdeelId` is positief, en `Aantal` ligt tussen 0,5 en 20.

| Methode en route | Gedrag |
| --- | --- |
| `POST /herstellingen/{id}/onderdelen` | Voegt bij geldige invoer een onderdeel toe aan de herstelling. Geeft status `201` met `HerstelOnderdeelDto`, of `404` als de herstelling niet bestaat. |

`TotaalPrijs` is de prijs van het onderdeel maal het aantal. De header `location` wijst naar `GET /herstellingen/{id}/onderdelen`.

Voer daarnaast handmatige validatie uit:

- het onderdeel bestaat, met een fout bij `OnderdeelId`;
- de herstelling heeft niet de status `Afgehaald`: een afgehaald toestel krijgt geen onderdelen meer. Zet die fout bij `Herstelling`.

Bij een aanvraag die zowel een onbekende herstelling als ongeldige invoer heeft, moet de API `404` teruggeven. Dat geldt ook voor `PUT /herstellingen/{id}`.

> [!TIP]
> Les 10 en les 10 van Boek 2 tonen hoe je de automatische `400` uitzet. Denk eraan wat dat betekent voor elk ander endpoint met een write-DTO.

---

### 4. Alles samen: een herstelling, van aanmelding tot onderdelen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een klant meldt een herstelling aan, een technieker krijgt ze, en er komen onderdelen bij. Zo komen alle stukken samen: je write-DTO's, je Data Annotations, de regel over openstaande herstellingen met de uitzondering voor de herstelling zelf, de volgorde van `404` en `400`, en je mapping naar een DTO met een berekend bedrag.

Elk endpoint schrijft bij elk verzoek een logbericht van niveau `Information`, en bij een `400` of een `404` een logbericht van niveau `Warning`.

#### Testscenario

Begin met een database die exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal.

1. Meld een herstelling aan met `{ "klantNaam": "H", "toestel": "Tablet", "probleem": "Scherm reageert niet", "kostprijs": 64.5, "techniekerId": 4 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `KlantNaam`.
2. Meld dezelfde herstelling aan met `"klantNaam": "Hermans"` en `"techniekerId": 99`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `TechniekerId`. Geen <code style="color:#f03e3e;font-weight:600">500</code>.
3. Meld ze aan met `"techniekerId": 4`, `"status": "Afgehaald"` en `"id": 1`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met herstelling 7 en status `Ontvangen`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/technieker/4</code> geeft herstelling 7.
4. Meld dezelfde herstelling aan met `"techniekerId": 2`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `TechniekerId`: technieker 2 heeft de openstaande herstellingen 2 en 6.
5. Werk herstelling 6 bij met `{ "klantNaam": "Willems", "toestel": "Desktop", "probleem": "Ventilator maakt lawaai", "kostprijs": 39.5, "techniekerId": 2 }`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>: herstelling 6 hoort al bij technieker 2. Haar status is nog altijd `In behandeling`.
6. Werk herstelling 1 bij met haar eigen gegevens, maar met `"techniekerId": 2`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `TechniekerId`. Herstelling 1 hoort nog altijd bij technieker 1.
7. Werk herstelling 99 bij met een lege klantnaam. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>, geen <code style="color:#f08c00;font-weight:600">400</code>.
8. Voeg aan herstelling 1 `{ "onderdeelId": 4, "aantal": 0 }` toe. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `Aantal`. Voeg dezelfde body toe aan herstelling 99. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>.
9. Voeg aan herstelling 1 `{ "onderdeelId": 99, "aantal": 1 }` toe. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `OnderdeelId`.
10. Voeg aan herstelling 4 `{ "onderdeelId": 5, "aantal": 1 }` toe. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `Herstelling`: herstelling 4 is afgehaald.
11. Voeg aan herstelling 1 `{ "id": 50, "onderdeelId": 4, "aantal": 2 }` toe. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met:

    ```json
    { "id": 8, "onderdeelId": 4, "onderdeelNaam": "Ventilator 120 mm", "aantal": 2, "totaalPrijs": 24.5 }
    ```

12. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1/prijs</code> geeft `{ "totaalPrijs": 147.25 }`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1/onderdelen</code> geeft drie onderdelen.
13. Meld een herstelling aan met `{ "klantNaam": "", "toestel": "", "probleem": "", "kostprijs": 5000, "techniekerId": 0 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met vijf velden in `errors`. Krijg je <code style="color:#37b24d;font-weight:600">201</code>, dan kijkt dit endpoint `ModelState` niet na.
