# 10_01

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Write-DTO's en validatie &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#37b24d">●○○</span> &nbsp;·&nbsp; ±2 uur

## Leerdoel

Na deze oefening kan je met Data Annotations op een write-DTO de eenvoudige regels laten nakijken nog voor je methode start, met je eigen teksten.

Je leert een artikel toevoegen met `Adapt<T>()` en bijwerken met `Adapt(bestaand)`, en met `ModelState.AddModelError()` en `ValidationProblem()` nakijken wat enkel de database weet: bestaat de leverancier?

Daarnaast merk je dat een <code style="color:#f08c00;font-weight:600">400</code> een andere vorm krijgt: niet langer één zin, maar per veld een lijst fouten.

## 

## Opdracht

De website wil voortaan zelf artikelen kunnen toevoegen en bijwerken. En de webontwikkelaar wil elke fout in de invoer in één vaste vorm terugkrijgen, zodat zijn formulier de fout naast het juiste veld kan tonen.

Jouw taak is om je write-DTO's te laten nakijken met Data Annotations, artikelen te laten toevoegen en bijwerken, en de leverancier van een artikel na te kijken voor je iets bewaart.

Via de API moet de website, net als in 09_01, alle artikelen en leveranciers kunnen opvragen, filteren en de fiche en de details tonen, leveranciers kunnen toevoegen, bijwerken en verwijderen, en artikelen bij een andere leverancier kunnen onderbrengen. Daarnaast moet ze:

1. een artikel kunnen toevoegen en bijwerken;
2. bij elke fout in de invoer zien bij welk veld ze hoort.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_01. Alle endpoints blijven werken, met dezelfde routes. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_01.

Eén ding verandert voor elk endpoint dat een write-DTO ontvangt: de vorm van een <code style="color:#f08c00;font-weight:600">400</code>. Tot nu toe gaf je API één zin terug. Vanaf deze oefening geeft ze, zoals les 10, een lijst fouten per veld:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Naam": [ "Een leverancier moet een naam hebben." ]
  },
  "traceId": "00-…-01"
}
```

De `traceId` is bij elk verzoek anders. In de testscenario's staat daarom enkel wat er in `errors` hoort.

> [!NOTE]
> Endpoints zonder write-DTO houden hun <code style="color:#f08c00;font-weight:600">400</code> met één zin, zoals <span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/leverancier/<span style="color:#e64980"><b>{id}</b></span></code> en <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel/<span style="color:#e64980"><b>{id}</b></span>/leverancier/<span style="color:#e64980"><b>{leverancierId}</b></span></code>. Daar komt de fout niet uit de invoer van een formulier, maar uit de toestand van je database.

---

### 2. Data Annotations op de write-DTO van een leverancier

Zet op de write-DTO van een leverancier uit 09_01 deze regels, met deze teksten:

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `naam` | verplicht, niet leeg | <code style="color:#845ef7">Een leverancier moet een naam hebben.</code> |
| `naam` | hoogstens 50 tekens | <code style="color:#845ef7">De naam van een leverancier telt hoogstens 50 tekens.</code> |
| `land` | verplicht, niet leeg | <code style="color:#845ef7">Een leverancier moet een land hebben.</code> |
| `land` | hoogstens 30 tekens | <code style="color:#845ef7">Het land telt hoogstens 30 tekens.</code> |

Haal daarna de `if` op de naam weg uit je controller: die controle doet je write-DTO nu, nog voor je methode start. De grenzen van 50 en 30 tekens zijn die van je kolommen in de database. Zo kan een te lange naam nooit meer tot een <code style="color:#f03e3e;font-weight:600">500</code> leiden.

> [!TIP]
> Je leerboek toont alle Data Annotations die je nodig hebt in hoofdstuk 33 van Boek 1, en bouwt ze stap voor stap in les 10 van Boek 2.

---

### 3. Een artikel toevoegen

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel</code> voegt een artikel toe. De body is een nieuwe write-DTO met enkel deze velden, en deze regels:

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `naam` | verplicht, hoogstens 100 tekens | <code style="color:#845ef7">Een artikel moet een naam hebben.</code> en <code style="color:#845ef7">De naam van een artikel telt hoogstens 100 tekens.</code> |
| `merk` | verplicht, hoogstens 50 tekens | <code style="color:#845ef7">Een artikel moet een merk hebben.</code> en <code style="color:#845ef7">Het merk telt hoogstens 50 tekens.</code> |
| `soort` | verplicht, hoogstens 30 tekens | <code style="color:#845ef7">Een artikel moet een soort hebben.</code> en <code style="color:#845ef7">De soort telt hoogstens 30 tekens.</code> |
| `prijs` | van 0,01 tot en met 10000 | <code style="color:#845ef7">De prijs ligt tussen 0,01 en 10000 euro.</code> |
| `aantalOpVoorraad` | van 0 tot en met 1000 | <code style="color:#845ef7">De voorraad ligt tussen 0 en 1000 stuks.</code> |
| `garantiejaren` | van 0 tot en met 10 | <code style="color:#845ef7">De garantie ligt tussen 0 en 10 jaar.</code> |
| `leverancierId` | minstens 1 | <code style="color:#845ef7">Kies een leverancier.</code> |

Bij geldige invoer maak je van de write-DTO een artikel met `Adapt<T>()`, bewaar je het, en geef je <code style="color:#37b24d;font-weight:600">201</code> terug met de read-DTO van het artikel uit 09_01. De header `location` wijst naar <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel/<span style="color:#e64980"><b>{id}</b></span></code> van het nieuwe artikel. Een Id in de body negeert je API, gewoon omdat de write-DTO er geen heeft.

> [!IMPORTANT]
> Een `[Required]` op `prijs`, `aantalOpVoorraad` of `garantiejaren` doet niets. Een getal heeft altijd een waarde: laat de client het veld weg, dan wordt het `0`. Welke Data Annotation houdt dat wel tegen?

> [!WARNING]
> Krijg je bij je eerste POST een <code style="color:#f03e3e;font-weight:600">500</code> met *23505* en *duplicate key*? Dan staan er artikelen in je tabel met een nummer dat de database niet zelf koos, bijvoorbeeld door een eigen SQL-script. Verwijder je database, en bouw ze opnieuw op met al je migraties: die zetten de teller na je startgegevens zelf juist.

---

### 4. Eigen controles: wat enkel de database weet

Of er een leverancier met die Id bestaat, kan een Data Annotation niet weten. Dat kijk je zelf na, in een private methode in je controller, zoals in les 10:

- Bestaat de leverancier niet, dan voeg je met `ModelState.AddModelError()` een fout toe bij `LeverancierId`, met <code style="color:#845ef7">We vonden geen leverancier met Id <span style="color:#e64980"><b>{leverancierId}</b></span>.</code>
- Daarna geeft je methode `ValidationProblem(ModelState)` terug als `ModelState` niet geldig is. Er wordt dan niets bewaard.

Ook de write-DTO van een leverancier krijgt een eigen controle. `partnerSinds` is een `DateTime`, en ook daar doet `[Required]` niets: laat de client het veld weg, dan wordt het de kleinste datum die C# kent. PostgreSQL weigert die datum, en je client krijgt een <code style="color:#f03e3e;font-weight:600">500</code>. Voeg daarom bij een <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> en een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> van een leverancier een fout toe bij `PartnerSinds` als de datum ontbreekt, met <code style="color:#845ef7">Geef de datum waarop de samenwerking begon.</code>

> [!TIP]
> Gebruik `ExistsAsync` van je generieke repository, die je sinds 07_01 hebt. Zo vraag je voor elke tabel of een Id bestaat, zonder het hele object op te halen.

---

### 5. Een artikel bijwerken

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel/<span style="color:#e64980"><b>{id}</b></span></code> werkt een artikel bij, met dezelfde write-DTO als punt 3.

- Bestaat het artikel niet, dan geeft je API <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">We vonden geen artikel met Id <span style="color:#e64980"><b>{id}</b></span>.</code>
- Daarna dezelfde eigen controle als bij de POST: bestaat de leverancier?
- Bij geldige invoer kopieer je de write-DTO in het artikel dat je net ophaalde, met `Adapt(bestaand)`, bewaar je, en geef je <code style="color:#37b24d;font-weight:600">204</code> terug.

Het Id in de route bepaalt welk artikel je bijwerkt. Een Id in de body verandert niets.

> [!WARNING]
> Maak je in een PUT een nieuw artikel met `Adapt<Artikel>()`, dan krijg je <code style="color:#37b24d;font-weight:600">204</code>, maar bewaart `SaveChangesAsync` niets: de context kent dat nieuwe object niet. Je leerboek legt het verschil uit in les 09 van Boek 2 en 43.

Het endpoint <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel/<span style="color:#e64980"><b>{id}</b></span>/leverancier/<span style="color:#e64980"><b>{leverancierId}</b></span></code> uit 07_01 blijft, met zijn eigen controles en berichten.

---

### 6. Alles samen: een artikel van invoer tot overzicht

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een artikel dat je toevoegt of bijwerkt, moet meteen kloppen in de details en in het overzicht van 09_01, ook als het van leverancier verandert. Zo komen alle stukken samen: je Data Annotations, je eigen controle, `Adapt<T>()` en `Adapt(bestaand)`, en de read-DTO's uit 09_01.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk leverancier 1 bij met een lege naam, land `België` en partner sinds `2015-03-01T00:00:00Z`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Naam`: <code style="color:#845ef7">Een leverancier moet een naam hebben.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/1</code> geeft nog altijd `TechDistri`.
2. Voeg een leverancier toe met enkel `{ "naam": "Kabelkoning", "land": "België" }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `PartnerSinds`: <code style="color:#845ef7">Geef de datum waarop de samenwerking begon.</code> Geen <code style="color:#f03e3e;font-weight:600">500</code>.
3. Voeg dit artikel toe. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met het artikel met Id 7 en zonder veld `leverancier`. De header `location` eindigt op `api/artikel/7`.

   ```json
   {
     "id": 99,
     "naam": "Freezer 36",
     "merk": "Arctic",
     "soort": "koeler",
     "prijs": 34.99,
     "aantalOpVoorraad": 8,
     "garantiejaren": 6,
     "leverancierId": 4
   }
   ```

4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/4/details</code> geeft `"aantalArtikelen": 1`, `"totaleVoorraad": 8`, en in `assortiment` enkel `{ "id": 7, "naam": "Freezer 36", "soort": "koeler", "prijs": 34.99 }`.
5. Voeg hetzelfde artikel toe, maar met een lege naam, een prijs van `0` en `"leverancierId": 0`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met drie velden in `errors`: `Naam`, `Prijs` en `LeverancierId`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/artikel</code> geeft zeven artikelen.
6. Voeg hetzelfde artikel toe als in stap 3, maar met `"leverancierId": 99`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `LeverancierId`: <code style="color:#845ef7">We vonden geen leverancier met Id 99.</code> Geen <code style="color:#f03e3e;font-weight:600">500</code>, en nog altijd zeven artikelen.
7. Werk artikel 7 bij met de body uit stap 3, maar met `"id": 3`, een prijs van `29.99`, `"aantalOpVoorraad": 5` en `"leverancierId": 1`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/artikel/7</code> toont die prijs, die voorraad en `"leverancierId": 1`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/artikel/3</code> geeft nog altijd de `Ryzen 5 7600X`.
8. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/details</code> geeft voor leverancier 1 `aantalArtikelen` `3` en `totaleVoorraad` `19`, en voor leverancier 4 `0` en `0`, met `"assortiment": []`.
9. Werk artikel 99 bij met de body uit stap 3. Je krijgt <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">We vonden geen artikel met Id 99.</code>
10. Verwijder leverancier 1. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Deze leverancier levert nog artikelen.</code>, als één zin, zoals in 07_01.
