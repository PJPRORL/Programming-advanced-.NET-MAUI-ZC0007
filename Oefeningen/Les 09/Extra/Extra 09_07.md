# 09_07

<b>Hoofdstuk 09</b> &nbsp;·&nbsp; DTO's en Mapster, in examenstijl &nbsp;·&nbsp; Herstelplaats &nbsp;·&nbsp; examenstijl &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je met read- en write-DTO's vastleggen wat je API toont en wat ze aanvaardt, en met Mapster omzetten tussen modellen en DTO's. Zoals op het examen: één opgave, in de stijl van de schoolopgaven 9.1 tot 9.4.

Je leert interne gegevens verbergen, een platte DTO samenstellen uit drie tabellen met berekende bedragen, en een record aanmaken onder een ander record, waarbij de API bepaalt wat de client niet mag bepalen.

Daarnaast merk je dat `IgnoreCycles` overbodig wordt zodra je API geen modellen meer teruggeeft.

## 

## Opdracht

Het personeel vindt dat de API te veel toont: de datum waarop een technieker in dienst kwam, is personeelsinformatie, en hoort niet aan de balie. En de JSON met `null` en `[null]` is voor de balie onleesbaar. Daarnaast wil een technieker zelf een herstelling op zijn naam aanmaken. De status bepaalt hij niet: een nieuwe herstelling is altijd `Ontvangen`.

Jouw taak is om je API om te bouwen naar DTO's met Mapster, een plat overzicht van een herstelling en een werkbon te maken, en een herstelling te laten aanmaken bij een technieker.

Via de API moet een medewerker, net als in 08_07, de herstellingen en de onderdelen beheren, opvragen en de cijfers zien, en de details en de werkbon opvragen. Daarnaast moet hij:

1. van een herstelling een overzicht kunnen opvragen, met haar onderdelen en wat de klant moet betalen;
2. een herstelling kunnen aanmaken bij een technieker.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 08_07. Alle endpoints blijven werken, met dezelfde routes, dezelfde controles en dezelfde statuscodes. Enkel hun JSON verandert, zoals hieronder beschreven. Je modellen, je database en je startgegevens veranderen niet.

Haal de instelling `IgnoreCycles` uit `Program.cs` weg, zoals les 09 vraagt.

---

### 2. Mapster en de structuur

Installeer Mapster in je project. Maak een map `DTOs`, met daarin een map per model, en een map `Configuration` met een klasse `MapperProfile` die `IRegister` implementeert, zoals in les 09. Zorg dat Mapster je `MapperProfile` vindt bij het opstarten.

> [!IMPORTANT]
> Gebruik DTO's aan de grens van je API: geen enkele actie geeft of ontvangt nog rechtstreeks een model. Een DTO bevat nooit een model, en een model nooit een DTO. Een DTO mag wel een andere DTO bevatten, zolang die niet terugverwijst.

---

### 3. De read-DTO's

Maak deze read-DTO's, met uitsluitend de genoemde properties:

| DTO | Properties |
| --- | --- |
| `TechniekerDto` | `Id` (`int`), `Naam` (`string`), `Specialisatie` (`string`) |
| `OnderdeelDto` | `Id` (`int`), `Naam` (`string`), `Beschrijving` (`string?`), `Prijs` (`decimal`) |
| `HerstellingDto` | `Id` (`int`), `KlantNaam` (`string`), `Toestel` (`string`), `Probleem` (`string`), `Status` (`string`), `Kostprijs` (`double`), `TechniekerId` (`int`) |
| `HerstellingDetailsDto` | dezelfde properties als `HerstellingDto`, plus `TechniekerNaam` (`string`) en `TechniekerSpecialisatie` (`string`) |
| `HerstelOnderdeelDto` | `Id` (`int`), `OnderdeelId` (`int`), `OnderdeelNaam` (`string`), `Aantal` (`double`), `TotaalPrijs` (`decimal`) |

- `InDienstSinds` is personeelsinformatie, zoals de interne notitie in schoolopgave 9.1: ze komt in geen enkel antwoord voor.
- `TechniekerNaam`, `TechniekerSpecialisatie` en `OnderdeelNaam` vult Mapster zelf, door de naam: hij zoekt `Technieker.Naam`, `Technieker.Specialisatie` en `Onderdeel.Naam`. Dat lukt enkel als de technieker of het onderdeel meegeladen is.
- `TotaalPrijs` is de prijs van het onderdeel maal het aantal. Leg die regel vast in je `MapperProfile`. Een `decimal` maal een `double` bouwt niet: zet het aantal om naar een `decimal`.

Welke DTO elk endpoint voortaan teruggeeft:

| Endpoint | Geeft terug |
| --- | --- |
| <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers</code> | een lijst `TechniekerDto` |
| <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen</code>, <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen/<span style="color:#e64980"><b>{id}</b></span></code>, en de <code style="color:#37b24d;font-weight:600">201</code> van <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen</code> | `OnderdeelDto` |
| elk endpoint dat vroeger een of meer herstellingen teruggaf, ook de <code style="color:#37b24d;font-weight:600">201</code> van <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen</code> en <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/volledig</code> | `HerstellingDto` |
| <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/<span style="color:#e64980"><b>{id}</b></span>/details</code> | `HerstellingDetailsDto` |
| <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/<span style="color:#e64980"><b>{id}</b></span>/onderdelen</code> | een lijst `HerstelOnderdeelDto`, gesorteerd op `OnderdeelId` |
| <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/<span style="color:#e64980"><b>{id}</b></span>/volledig</code> en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/<span style="color:#e64980"><b>{id}</b></span>/werkbon</code> | zie punt 5 |

Pas `GetHerstelOnderdelenAsync` aan: ze laadt voortaan elk onderdeel mee, met `Include`. Anders blijven `OnderdeelNaam` leeg en `TotaalPrijs` `0`.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1/details</code> geeft nu als resultaat:

```json
{
  "id": 1,
  "klantNaam": "Peeters",
  "toestel": "Laptop",
  "probleem": "Scherm gebarsten",
  "status": "In behandeling",
  "kostprijs": 189.5,
  "techniekerId": 1,
  "techniekerNaam": "Sven Mertens",
  "techniekerSpecialisatie": "Laptops"
}
```

---

### 4. De write-DTO's

De client stuurt voortaan enkel nog wat hij mag invullen:

| DTO | Properties | Voor |
| --- | --- | --- |
| `HerstellingWriteDto` | `KlantNaam`, `Toestel`, `Probleem`, `Status`, `Kostprijs`, `TechniekerId` | <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen</code> en <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/<span style="color:#e64980"><b>{id}</b></span></code> |
| `HerstelOnderdeelWriteDto` | `OnderdeelId` (`int`), `Aantal` (`double`) | de lijnen van `HerstellingVolledigDto` |
| `HerstellingVolledigDto` | dezelfde properties als `HerstellingWriteDto`, plus `HerstelOnderdelen`, een lijst `HerstelOnderdeelWriteDto` | <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/volledig</code> |
| `OnderdeelWriteDto` | `Naam`, `Beschrijving`, `Prijs` | <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen</code> en <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen/<span style="color:#e64980"><b>{id}</b></span></code> |

De types zijn die van het model. Geen enkele write-DTO heeft een `Id`: wat de client als `id` of `herstellingId` meestuurt, negeert je API, gewoon omdat de DTO het niet kent. De controles en de statuscodes blijven dezelfde.

Hoe je van een write-DTO een model maakt, kies je zelf: met de hand, of met Mapster, met `Adapt<Herstelling>()` voor een nieuw model en `Adapt(bestaand)` om een opgehaald model bij te werken.

> [!WARNING]
> Les 09 vermeldt Data Annotations op write-DTO's. Gebruik ze hier nog niet: ze geven een eigen <code style="color:#f08c00;font-weight:600">400</code>, met een body. Je API belooft hier een <code style="color:#f08c00;font-weight:600">400</code> zonder body, zoals de schoolopgaven. Data Annotations komen in les 10.

---

### 5. Het overzicht en de werkbon, plat

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/<span style="color:#e64980"><b>{id}</b></span>/volledig</code> geeft voortaan een `HerstellingOverzichtDto`, plat in één object, zoals het overzicht in schoolopgave 9.3:

| Property | Type | Wat erin staat |
| --- | --- | --- |
| `Id`, `KlantNaam`, `Toestel`, `Status`, `Kostprijs` | zoals in het model | de gegevens van de herstelling |
| `TechniekerNaam` | `string` | de naam van haar technieker |
| `OnderdelenPrijs` | `decimal` | de som van de `TotaalPrijs` van al haar onderdelen; `0` als er geen zijn |
| `TeBetalen` | `decimal` | de kostprijs plus de onderdelenprijs |
| `Onderdelen` | lijst `HerstelOnderdeelDto` | haar herstelonderdelen, gesorteerd op `OnderdeelId`; `[]` als er geen zijn |

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/6/volledig</code> geeft als resultaat:

```json
{
  "id": 6,
  "klantNaam": "Willems",
  "toestel": "Desktop",
  "status": "In behandeling",
  "kostprijs": 35.5,
  "techniekerNaam": "Nora Aerts",
  "onderdelenPrijs": 28.25,
  "teBetalen": 63.75,
  "onderdelen": [
    { "id": 5, "onderdeelId": 4, "onderdeelNaam": "Ventilator 120 mm", "aantal": 2, "totaalPrijs": 24.50 },
    { "id": 4, "onderdeelId": 5, "onderdeelNaam": "Thermische pasta", "aantal": 0.5, "totaalPrijs": 3.75 }
  ]
}
```

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">techniekers/<span style="color:#e64980"><b>{id}</b></span>/werkbon</code> geeft voortaan een `WerkbonDto`:

| Property | Type | Wat erin staat |
| --- | --- | --- |
| `Id`, `Naam`, `Specialisatie` | zoals in het model | de gegevens van de technieker, zonder `InDienstSinds` |
| `AantalOpen` | `int` | het aantal herstellingen dat nog openstaat: hun status is niet `Klaar` en niet `Afgehaald` |
| `Herstellingen` | lijst `HerstellingOverzichtDto` | al zijn herstellingen, op Id gesorteerd, elk zoals hierboven; `[]` als er geen zijn |

Beide endpoints sturen nog altijd één query naar de database. De berichten in je log en de <code style="color:#f08c00;font-weight:600">404</code> blijven die van 08_07.

> [!NOTE]
> Een `decimal` kan extra nullen tonen, zoals `24.50` of `3.750`. Dat is hetzelfde getal: vergelijk bedragen als getal.

> [!TIP]
> Les 09 raadt af om veel te rekenen in je `MapperProfile`. Beslis zelf waar `OnderdelenPrijs`, `TeBetalen` en `AantalOpen` berekend worden, en waarom daar.

---

### 6. Alles samen: een herstelling aanmaken bij een technieker

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een technieker maakt zelf een herstelling aan, op zijn naam. Wat hij niet mag bepalen, bepaalt de API, zoals schoolopgave 9.2 met de goedkeuring van een activiteit, en schoolopgave 9.4 met een inschrijving onder een deelnemer.

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">techniekers/<span style="color:#e64980"><b>{id}</b></span>/herstellingen</code>

Maak een write-DTO `HerstellingAanmeldDto` met uitsluitend `KlantNaam` (`string`), `Toestel` (`string`), `Probleem` (`string`) en `Kostprijs` (`double`):

```json
{ "klantNaam": "Hermans", "toestel": "Tablet", "probleem": "Scherm reageert niet", "kostprijs": 64.5 }
```

Controleer in deze volgorde:

1. de technieker bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body. Vraag het met `ExistsAsync`;
2. de klantnaam, het toestel of het probleem is leeg, ook na trimmen, of de kostprijs is kleiner dan 0: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body.

Anders maak je de herstelling aan: met de hoogste Id plus één, de status `Ontvangen`, en de technieker uit de route, wat de client ook meestuurt. Je bewaart ze, en geeft <code style="color:#37b24d;font-weight:600">201 Created</code> terug met de `HerstellingDto` van de nieuwe herstelling. De header `location` wijst naar <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/<span style="color:#e64980"><b>{id}</b></span></code>.

Een fout verandert niets aan je database. Het endpoint schrijft bij elk verzoek een logbericht van niveau `Information`, en bij een <code style="color:#f08c00;font-weight:600">400</code> of een <code style="color:#f08c00;font-weight:600">404</code> een logbericht van niveau `Warning`.

#### Testscenario

Begin met een database die exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal.

1. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers</code> geeft de vier techniekers, zonder `inDienstSinds`. Ook <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/1/werkbon</code> toont nergens `inDienstSinds`.
2. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1</code> geeft herstelling 1 met precies de zeven properties van `HerstellingDto`: geen veld `technieker` of `herstelOnderdelen`, ook niet met `null`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1/details</code> geeft de JSON uit punt 3.
3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/6/onderdelen</code> geeft twee onderdelen: eerst herstelonderdeel 5, `Ventilator 120 mm`, met `totaalPrijs` `24.5`, dan herstelonderdeel 4, `Thermische pasta`, met `totaalPrijs` `3.75`.
4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/6/volledig</code> geeft de JSON uit punt 5. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/4/volledig</code> geeft `"onderdelenPrijs": 0`, `"teBetalen": 45.25` en `"onderdelen": []`. In je terminal staat bij elk verzoek één query.
5. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/1/werkbon</code> geeft `"aantalOpen": 1`, en de herstellingen 1 en 3, in die volgorde. Herstelling 1 heeft `"teBetalen": 312.25`, herstelling 3 `"teBetalen": 199.25`.
6. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/4/werkbon</code> geeft `"aantalOpen": 0` en `"herstellingen": []`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/99/werkbon</code> geeft <code style="color:#f08c00;font-weight:600">404</code> zonder body.
7. Maak de herstelling hierboven aan bij technieker 99. Je krijgt <code style="color:#f08c00;font-weight:600">404</code> zonder body. Maak ze aan bij technieker 4, met als klantnaam drie spaties. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> zonder body. Doe het nog eens met een kostprijs van `-5`: weer <code style="color:#f08c00;font-weight:600">400</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen</code> geeft nog altijd zes herstellingen.
8. Maak de herstelling hierboven aan bij technieker 4, met in de body ook `"status": "Klaar"`, `"id": 50` en `"techniekerId": 1`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met:

   ```json
   { "id": 7, "klantNaam": "Hermans", "toestel": "Tablet", "probleem": "Scherm reageert niet", "status": "Ontvangen", "kostprijs": 64.5, "techniekerId": 4 }
   ```

   De header `Location` eindigt op `/herstellingen/7`; hoofdletters tellen daarbij niet.
9. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/4/werkbon</code> geeft `"aantalOpen": 1`, en herstelling 7 met `"teBetalen": 64.5` en `"onderdelen": []`.
10. Voeg een onderdeel toe met `{ "id": 50, "naam": "SSD 1 TB", "beschrijving": "NVMe", "prijs": 79.99, "herstelOnderdelen": [] }`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met `{ "id": 7, "naam": "SSD 1 TB", "beschrijving": "NVMe", "prijs": 79.99 }`.
11. Werk herstelling 2 bij met `{ "klantNaam": "Janssens", "toestel": "Desktop", "probleem": "Start niet op", "status": "In behandeling", "kostprijs": 75, "techniekerId": 2, "id": 9 }`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/2</code> toont status `In behandeling`, en Id 2.
12. Kijk na: geen enkele actie in je controllers heeft nog een model als parameter of als type van haar antwoord, en `Program.cs` bevat geen `IgnoreCycles` meer.
