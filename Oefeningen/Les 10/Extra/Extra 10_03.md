# 10_03

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Validatie over twee niveaus, eerst 404 en dan 400 &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je een write-DTO met een lijst erin laten nakijken: ASP.NET Core kijkt elke bestellijn in de lijst na, en zegt bij welke lijn de fout zit.

Je leert de automatische <code style="color:#f08c00;font-weight:600">400</code> uitzetten, zodat je API zelf de volgorde bepaalt: eerst nakijken of iets bestaat, dan pas of de invoer klopt, zoals de schoolopgave met de makerspace.

Daarnaast merk je wat dat kost: zodra de automatische <code style="color:#f08c00;font-weight:600">400</code> uit staat, moet elk endpoint met een write-DTO zelf `ModelState` nakijken, ook in je andere controllers.

## 

## Opdracht

De boekhouding plaatst volledige bestellingen in één keer. Gaat er één lijn fout, dan wil ze weten welke, en mag er niets bewaard worden. En wie een lijn bijwerkt die niet meer bestaat, moet dat eerst horen, nog voor de fouten in zijn formulier.

Jouw taak is om de write-DTO's uit 09_03 te laten nakijken met Data Annotations, ook de lijnen in een volledige bestelling, de regels die je database nodig hebben in eigen controles te zetten, en de volgorde van <code style="color:#f08c00;font-weight:600">404</code> en <code style="color:#f08c00;font-weight:600">400</code> zelf te bepalen.

Via de API moet een medewerker, net als in 09_03, bestellijnen en bestellingen kunnen beheren, de fiche en het klantenoverzicht kunnen opvragen, een volledige bestelling kunnen plaatsen en de details kunnen tonen. Daarnaast moet hij:

1. bij een fout in een volledige bestelling zien in welke lijn ze zit;
2. geen twee bestellingen met dezelfde referentie kunnen plaatsen;
3. bij een lijn die niet bestaat altijd een <code style="color:#f08c00;font-weight:600">404</code> krijgen, wat er ook in de body staat.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_03. Alle endpoints blijven werken, met dezelfde routes. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_03.

Vanaf deze oefening geeft elk endpoint met een write-DTO een <code style="color:#f08c00;font-weight:600">400</code> in de vorm van les 10: een lijst fouten per veld, in `errors`, met `ValidationProblem()`. In de testscenario's staat enkel wat er in `errors` hoort. Endpoints zonder write-DTO, zoals <span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestelling/<span style="color:#e64980"><b>{id}</b></span></code>, houden hun <code style="color:#f08c00;font-weight:600">400</code> met één zin.

---

### 2. Data Annotations op elke write-DTO

Zet deze regels op de write-DTO's uit 09_03. De grenzen van de tekens zijn die van je kolommen in de database.

| Velden van | Veld | Regel | Tekst bij een fout |
|------------|------|-------|--------------------|
| een bestellijn | `omschrijving` | verplicht, hoogstens 200 tekens | <code style="color:#845ef7">Een bestellijn moet een omschrijving hebben.</code> en <code style="color:#845ef7">De omschrijving telt hoogstens 200 tekens.</code> |
| een bestellijn | `aantal` | van 1 tot en met 999 | <code style="color:#845ef7">Het aantal ligt tussen 1 en 999.</code> |
| een bestellijn | `stukPrijs` | van 0,01 tot en met 100000 | <code style="color:#845ef7">De stukprijs moet groter zijn dan 0.</code> |
| een nieuwe bestellijn | `bestellingId` | minstens 1 | <code style="color:#845ef7">Kies een bestelling.</code> |
| een bestelling | `referentie` | verplicht, hoogstens 20 tekens | <code style="color:#845ef7">Een bestelling moet een referentie hebben.</code> en <code style="color:#845ef7">De referentie telt hoogstens 20 tekens.</code> |
| een bestelling | `klantnaam` | verplicht, hoogstens 100 tekens | <code style="color:#845ef7">Een bestelling moet een klantnaam hebben.</code> en <code style="color:#845ef7">De klantnaam telt hoogstens 100 tekens.</code> |
| een volledige bestelling | `bestellijnen` | verplicht, minstens één lijn | <code style="color:#845ef7">Een bestelling moet minstens één bestellijn hebben.</code> |

De regels van een bestellijn gelden voor <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestellijn</code>, voor <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestellijn/<span style="color:#e64980"><b>{id}</b></span></code>, en voor elke lijn in <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestelling/volledig</code>. Je hebt daar in 09_03 drie verschillende DTO's voor gemaakt: elk krijgt dezelfde regels.

Haal daarna de `if`'s voor deze regels weg uit je controllers.

> [!IMPORTANT]
> Een lijst in een write-DTO wordt vanzelf nagekeken: ASP.NET Core kijkt de Data Annotations van elke lijn na. Een fout in de tweede lijn staat in `errors` bij `Bestellijnen[1].StukPrijs`: de eerste lijn heeft nummer 0.

> [!WARNING]
> Stuurt de client het veld `bestellijnen` niet mee, dan is de lijst `null`. `[MinLength]` laat een lege waarde door: het kijkt enkel na hoe lang een lijst is die er is. Wat zet je er nog bij?

---

### 3. Eigen controles

Schrijf in elke controller een private methode met de eigen controles van zijn write-DTO's, en zet elke fout met `ModelState.AddModelError()` bij haar veld:

- bij een nieuwe bestellijn: de bestelling bestaat niet: <code style="color:#845ef7">We vonden geen bestelling met Id <span style="color:#e64980"><b>{bestellingId}</b></span>.</code>, bij `BestellingId`;
- bij een nieuwe bestelling en een volledige bestelling: er is al een bestelling met die referentie: <code style="color:#845ef7">De referentie <span style="color:#e64980"><b>{referentie}</b></span> is al gebruikt.</code>, bij `Referentie`.

Lukt een controle niet, dan bewaar je niets. Bij een volledige bestelling betekent dat: geen bestelling, en geen enkele lijn.

---

### 4. Eerst 404, dan 400

Met `[ApiController]` start je methode niet als een Data Annotation faalt. Een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestellijn/<span style="color:#e64980"><b>{id}</b></span></code> naar een lijn die niet bestaat, met een foute body, geeft dus <code style="color:#f08c00;font-weight:600">400</code>. De boekhouding wil dan <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">We vonden geen actieve bestellijn met Id <span style="color:#e64980"><b>{id}</b></span>.</code>: de lijn bestaat niet, dus de fouten in de body doen er niet toe.

Zet daarom in Program.cs de automatische <code style="color:#f08c00;font-weight:600">400</code> uit, met `SuppressModelStateInvalidFilter`, zoals in stap 7 van les 10 van Boek 2. Daarna bepaalt elke methode zelf de volgorde:

1. bestaat wat in de route staat? Zo niet: <code style="color:#f08c00;font-weight:600">404</code>;
2. is `ModelState` geldig, na je eigen controles? Zo niet: `ValidationProblem(ModelState)`;
3. pas dan: mappen, bewaren, en het antwoord.

> [!WARNING]
> `SuppressModelStateInvalidFilter` geldt voor je hele API, niet voor één endpoint. Elk endpoint met een write-DTO moet nu zelf `ModelState` nakijken, ook <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestelling</code>, waar niets anders verandert. Vergeet je er één, dan bewaart dat endpoint een bestelling zonder klantnaam.

> [!TIP]
> Stuurt de client een tekst waar een getal hoort, zoals `"12,50"` tussen aanhalingstekens, dan kan ASP.NET Core geen write-DTO maken. Je parameter is dan `null`, en de fout staat in `ModelState`. Kijk je `ModelState` na voor je de parameter gebruikt, dan krijgt de client een <code style="color:#f08c00;font-weight:600">400</code> in plaats van een <code style="color:#f03e3e;font-weight:600">500</code>.

---

### 5. Alles samen: een volledige bestelling, alles of niets

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een volledige bestelling wordt in één keer nagekeken, tot in elke lijn, en wordt enkel bewaard als alles klopt. Zo komen alle stukken samen: Data Annotations over twee niveaus, je eigen controle op de referentie, de volgorde die je zelf bepaalt, en de details uit 09_03.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal.

1. Voeg een lijn toe met `{ "omschrijving": "Koeler Noctua NH-D15", "aantal": 1, "stukPrijs": 0, "bestellingId": 3 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `StukPrijs`: <code style="color:#845ef7">De stukprijs moet groter zijn dan 0.</code>
2. Voeg dezelfde lijn toe, met een stukprijs van `109.95` en `"bestellingId": 99`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `BestellingId`: <code style="color:#845ef7">We vonden geen bestelling met Id 99.</code> Geen <code style="color:#f03e3e;font-weight:600">500</code>.
3. Voeg dezelfde lijn toe, met `"bestellingId": 3`, `"id": 99` en `"isActief": false`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met een lijn met Id 7 die actief is en bij bestelling 3 hoort.
4. Werk lijn 99 bij met `{ "omschrijving": "", "aantal": 0, "stukPrijs": 0 }`. Je krijgt <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">We vonden geen actieve bestellijn met Id 99.</code>, geen <code style="color:#f08c00;font-weight:600">400</code>.
5. Werk lijn 7 bij met dezelfde body. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met drie velden in `errors`: `Omschrijving`, `Aantal` en `StukPrijs`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/7</code> is niet veranderd.
6. Plaats een volledige bestelling met `{ "referentie": "BB-2026-010", "klantnaam": "Ruben Claes", "bestellijnen": [] }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Bestellijnen`: <code style="color:#845ef7">Een bestelling moet minstens één bestellijn hebben.</code> Laat het veld `bestellijnen` weg. Je krijgt dezelfde fout.
7. Plaats deze volledige bestelling. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Bestellijnen[1].StukPrijs`: <code style="color:#845ef7">De stukprijs moet groter zijn dan 0.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling</code> geeft nog altijd drie bestellingen, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/alles</code> zeven lijnen.

   ```json
   {
     "referentie": "BB-2026-010",
     "klantnaam": "Ruben Claes",
     "bestellijnen": [
       { "omschrijving": "Moederbord MSI B650", "aantal": 1, "stukPrijs": 189.9 },
       { "omschrijving": "Geheugen 32 GB DDR5", "aantal": 2, "stukPrijs": 0 }
     ]
   }
   ```

8. Plaats dezelfde bestelling, met een stukprijs van `99.5` in de tweede lijn, maar met referentie `BB-2026-001`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Referentie`: <code style="color:#845ef7">De referentie BB-2026-001 is al gebruikt.</code> Nog altijd drie bestellingen.
9. Plaats dezelfde bestelling met referentie `BB-2026-010`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code> met bestelling 4 in de vorm van punt 5 van 09_03: `totaalActief` `388.9`, en twee actieve lijnen met de Id's 8 en 9.
10. Voeg een bestelling toe met `{ "referentie": "BB-2026-011", "klantnaam": "" }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Klantnaam`: <code style="color:#845ef7">Een bestelling moet een klantnaam hebben.</code> Krijg je <code style="color:#37b24d;font-weight:600">201</code>, dan kijkt dit endpoint `ModelState` niet na.
11. Voeg een lijn toe met `{ "omschrijving": "Kabel", "aantal": 1, "stukPrijs": "12,50", "bestellingId": 3 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `$.stukPrijs`. Geen <code style="color:#f03e3e;font-weight:600">500</code>.
