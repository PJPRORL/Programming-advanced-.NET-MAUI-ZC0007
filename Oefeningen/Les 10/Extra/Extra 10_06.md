# 10_06

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Validatie die afhangt van de zaal, eerst 404 en dan 400 &nbsp;·&nbsp; Concertzaal &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je een eigen controle schrijven die bij een PUT anders rekent dan bij een POST: de stoel van het ticket zelf telt niet als verkocht, zoals het eigen apparaat in de schoolopgave met de makerspace.

Je leert de automatische <code style="color:#f08c00;font-weight:600">400</code> uitzetten, zodat je API eerst nakijkt of een ticket bestaat en pas daarna of de invoer klopt, en een lijst in de body laten nakijken, ticket per ticket.

Daarnaast merk je wat dat kost: zodra de automatische <code style="color:#f08c00;font-weight:600">400</code> uit staat, moet elk endpoint met een write-DTO zelf `ModelState` nakijken, ook in je andere controllers.

## 

## Opdracht

De kassa verkoopt en wijzigt tickets via een formulier. Een stoel die al verkocht is, mag ze niet nog eens verkopen, maar een ticket wijzigen zonder van stoel te veranderen moet altijd kunnen. En wie een ticket wijzigt dat niet bestaat, moet dat eerst horen.

Jouw taak is om de write-DTO's uit 09_06 te laten nakijken met Data Annotations, de controles op concerten en stoelen in eigen controles te zetten, en de volgorde van <code style="color:#f08c00;font-weight:600">404</code> en <code style="color:#f08c00;font-weight:600">400</code> zelf te bepalen.

Via de API moet een medewerker, net als in 09_06, tickets en concerten kunnen beheren, tickets kunnen verhuizen en herstellen, groepen kunnen verkopen, de opbrengst en het jaaroverzicht kunnen opvragen en de details kunnen tonen. Daarnaast moet hij:

1. bij elke fout in een formulier zien bij welk veld ze hoort;
2. een ticket kunnen wijzigen zonder dat zijn eigen stoel als verkocht telt;
3. bij een ticket dat niet bestaat altijd een <code style="color:#f08c00;font-weight:600">404</code> krijgen, wat er ook in de body staat.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_06. Alle endpoints blijven werken, met dezelfde routes. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_06.

Vanaf deze oefening geeft elk endpoint met een write-DTO een <code style="color:#f08c00;font-weight:600">400</code> in de vorm van les 10: een lijst fouten per veld, in `errors`, met `ValidationProblem()`. In de testscenario's staat enkel wat er in `errors` hoort. Een <code style="color:#f08c00;font-weight:600">404</code> blijft zonder body. Endpoints zonder write-DTO, zoals <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/verhuis/<span style="color:#e64980"><b>{id}</b></span>/<span style="color:#e64980"><b>{rij}</b></span>/<span style="color:#e64980"><b>{stoel}</b></span></code>, houden hun <code style="color:#f08c00;font-weight:600">400</code> met één zin.

---

### 2. Data Annotations op elke write-DTO

Zet deze regels op de write-DTO's uit 09_06. De grens van 100 tekens is die van je kolommen in de database.

| Velden van | Veld | Regel | Tekst bij een fout |
|------------|------|-------|--------------------|
| een ticket | `naam` | verplicht, hoogstens 100 tekens | <code style="color:#845ef7">Een ticket moet op naam staan.</code> en <code style="color:#845ef7">De naam telt hoogstens 100 tekens.</code> |
| een ticket | `rij` | van 1 tot en met 20 | <code style="color:#845ef7">De rij ligt tussen 1 en 20.</code> |
| een ticket | `stoel` | van 1 tot en met 30 | <code style="color:#845ef7">De stoel ligt tussen 1 en 30.</code> |
| een ticket | `prijs` | van 0,01 tot en met 500 | <code style="color:#845ef7">De prijs ligt tussen 0,01 en 500 euro.</code> |
| een nieuw ticket | `concertId` | minstens 1 | <code style="color:#845ef7">Kies een concert.</code> |
| een concert | `titel` | verplicht, hoogstens 100 tekens | <code style="color:#845ef7">Een concert moet een titel hebben.</code> en <code style="color:#845ef7">De titel telt hoogstens 100 tekens.</code> |

De regels van een ticket gelden voor <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets</code>, voor <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/<span style="color:#e64980"><b>{id}</b></span></code>, en voor elk ticket in <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/groep</code>.

Haal daarna de `if`'s voor deze regels weg uit je controllers.

> [!IMPORTANT]
> De body van <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/groep</code> is een lijst. ASP.NET Core kijkt elk ticket in de lijst na. Een fout in de naam van het tweede ticket staat in `errors` bij `[1].Naam`: het eerste ticket heeft nummer 0.

---

### 3. Eigen controles

Schrijf in elke controller een private methode met de eigen controles van zijn write-DTO's, en zet elke fout met `ModelState.AddModelError()` bij haar veld.

Bij een concert:

- de datum ontbreekt: <code style="color:#845ef7">Een concert moet een datum hebben.</code>, bij `Datum`. Een `DateTime` heeft altijd een waarde, dus `[Required]` helpt hier niet.

Bij een nieuw ticket:

- het concert bestaat niet: <code style="color:#845ef7">We vonden geen concert met Id <span style="color:#e64980"><b>{concertId}</b></span>.</code>, bij `ConcertId`;
- de stoel is in dat concert al verkocht: <code style="color:#845ef7">Rij <span style="color:#e64980"><b>{rij}</b></span> stoel <span style="color:#e64980"><b>{stoel}</b></span> is al verkocht.</code>, bij `Stoel`.

Bij het wijzigen van een ticket:

- de stoel is in zijn concert al verkocht aan een **ander** ticket: dezelfde tekst, bij `Stoel`. Blijft een ticket op zijn eigen stoel, dan is dat geen fout.

Bij een groep, met de fout bij het ticket waar ze over gaat:

- de lijst is leeg: <code style="color:#845ef7">Een groep moet minstens één ticket bevatten.</code>, bij `Groep`;
- een stoel komt een tweede keer voor: <code style="color:#845ef7">Rij <span style="color:#e64980"><b>{rij}</b></span> stoel <span style="color:#e64980"><b>{stoel}</b></span> komt twee keer voor in deze groep.</code>, bij `[n].Stoel` van het tweede ticket met die stoel;
- een stoel is al verkocht: <code style="color:#845ef7">Rij <span style="color:#e64980"><b>{rij}</b></span> stoel <span style="color:#e64980"><b>{stoel}</b></span> is al verkocht.</code>, bij `[n].Stoel` van dat ticket;
- het concert van een ticket bestaat niet: <code style="color:#845ef7">We vonden geen concert met Id <span style="color:#e64980"><b>{concertId}</b></span>.</code>, bij `[n].ConcertId`.

Lukt een controle niet, dan bewaar je niets. Bij een groep betekent dat: geen enkel ticket.

> [!TIP]
> Geannuleerde tickets telt je API voor de stoelen nu al mee of niet. Houd dat zoals het is. Deze oefening verandert enkel de vorm van de fout.

---

### 4. Eerst 404, dan 400

Met `[ApiController]` start je methode niet als een Data Annotation faalt. Een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/<span style="color:#e64980"><b>{id}</b></span></code> naar een ticket dat niet bestaat, met een foute body, geeft dus <code style="color:#f08c00;font-weight:600">400</code>. De kassa wil dan <code style="color:#f08c00;font-weight:600">404</code>: het ticket bestaat niet, dus de fouten in de body doen er niet toe.

Zet daarom in Program.cs de automatische <code style="color:#f08c00;font-weight:600">400</code> uit, met `SuppressModelStateInvalidFilter`, zoals in stap 7 van les 10 van Boek 2. Daarna bepaalt elke methode zelf de volgorde:

1. bestaat wat in de route staat? Zo niet: <code style="color:#f08c00;font-weight:600">404</code>;
2. is `ModelState` geldig, na je eigen controles? Zo niet: `ValidationProblem(ModelState)`;
3. pas dan: mappen, bewaren, en het antwoord.

> [!WARNING]
> `SuppressModelStateInvalidFilter` geldt voor je hele API. Elk endpoint met een write-DTO moet nu zelf `ModelState` nakijken, ook <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">concerten</code>. Vergeet je er één, dan bewaart dat endpoint een concert zonder titel.

---

### 5. Alles samen: één stoel, één ticket

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Tickets worden verkocht, gewijzigd en in groep verkocht, en geen stoel raakt twee keer verkocht. Zo komen alle stukken samen: je Data Annotations, de controle die bij een PUT het eigen ticket overslaat, de volgorde die je zelf bepaalt, een lijst die ticket per ticket wordt nagekeken, en de details uit 09_06.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Verkoop een ticket met `{ "naam": "", "rij": 0, "stoel": 5, "prijs": 30, "concertId": 2 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met twee velden in `errors`: `Naam` en `Rij`.
2. Verkoop een ticket met `{ "naam": "Jonas Wouters", "rij": 1, "stoel": 5, "prijs": 30, "concertId": 99 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `ConcertId`: <code style="color:#845ef7">We vonden geen concert met Id 99.</code> Geen <code style="color:#f03e3e;font-weight:600">500</code>.
3. Verkoop dit ticket. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met een ticket met Id 7 dat niet geannuleerd is en bij concert 2 hoort.

   ```json
   { "id": 99, "naam": "Jonas Wouters", "rij": 1, "stoel": 5, "prijs": 30, "isGeannuleerd": true, "concertId": 2 }
   ```

4. Verkoop een ticket voor `Lies Martens`, op dezelfde stoel van concert 2. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Stoel`: <code style="color:#845ef7">Rij 1 stoel 5 is al verkocht.</code> Verkoop het op rij 1 stoel 7. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met Id 8.
5. Wijzig ticket 7 met `{ "naam": "Jonas Wouters", "rij": 1, "stoel": 5, "prijs": 35 }`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>: rij 1 stoel 5 is van ticket 7 zelf. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> tickets/7</code> toont een prijs van 35.
6. Wijzig ticket 7 met dezelfde body, maar op stoel 7. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Stoel`: <code style="color:#845ef7">Rij 1 stoel 7 is al verkocht.</code> Ticket 7 zit nog altijd op stoel 5.
7. Wijzig ticket 99 met `{ "naam": "", "rij": 0, "stoel": 0, "prijs": 0 }`. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>, zonder body, geen <code style="color:#f08c00;font-weight:600">400</code>.
8. Wijzig ticket 7 met een lege naam, en verder de body uit stap 5. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Naam`: <code style="color:#845ef7">Een ticket moet op naam staan.</code>
9. Voeg een concert toe met enkel `{ "titel": "Kerstconcert" }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Datum`: <code style="color:#845ef7">Een concert moet een datum hebben.</code> Voeg een concert toe met `{ "titel": "", "datum": "2027-12-20T20:00:00Z" }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `Titel`. Krijg je <code style="color:#37b24d;font-weight:600">201</code>, dan kijkt dit endpoint `ModelState` niet na.
10. Verkoop deze groep. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `[1].Naam`: <code style="color:#845ef7">Een ticket moet op naam staan.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> concerten/2/details</code> geeft nog altijd de tickets 5, 6, 7 en 8.

    ```json
    [
      { "naam": "Sara Peeters", "rij": 2, "stoel": 1, "prijs": 25, "concertId": 2 },
      { "naam": "", "rij": 2, "stoel": 2, "prijs": 25, "concertId": 2 }
    ]
    ```

11. Verkoop dezelfde groep, maar met `Tom Peeters` als tweede naam, en ook op rij 2 stoel 1. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `[1].Stoel`: <code style="color:#845ef7">Rij 2 stoel 1 komt twee keer voor in deze groep.</code>
12. Verkoop een lege groep: `[]`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Groep`: <code style="color:#845ef7">Een groep moet minstens één ticket bevatten.</code>
13. Verkoop de groep uit stap 11, met `Tom Peeters` op rij 2 stoel 2. Je krijgt <code style="color:#37b24d;font-weight:600">200</code>, met de tickets 9 en 10. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> concerten/2/details</code> geeft nu zes tickets.
