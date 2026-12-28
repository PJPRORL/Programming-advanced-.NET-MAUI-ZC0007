# 10_04

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Write-DTO's en validatie &nbsp;·&nbsp; Dierenasiel &nbsp;·&nbsp; niveau <span style="color:#37b24d">●○○</span> &nbsp;·&nbsp; ±2 uur

## Leerdoel

Na deze oefening kan je met Data Annotations op een write-DTO de eenvoudige regels laten nakijken nog voor je methode start, met je eigen teksten.

Je leert een dier toevoegen met `Adapt<T>()` en bijwerken met `Adapt(bestaand)`, en met `ModelState.AddModelError()` en `ValidationProblem()` nakijken wat enkel de database weet: bestaat het verblijf, en is er nog plaats?

Daarnaast merk je dat een controle bij een PUT soms anders moet rekenen dan bij een POST: een dier dat al in een verblijf woont, neemt daar geen tweede plaats in.

## 

## Opdracht

Het asiel wil nieuwe dieren voortaan zelf via de API inschrijven, en hun gegevens kunnen aanpassen. Het formulier aan de balie moet elke fout naast het juiste veld kunnen tonen.

Jouw taak is om je write-DTO's te laten nakijken met Data Annotations, dieren te laten toevoegen en bijwerken, en het verblijf van een dier na te kijken voor je iets bewaart.

Via de API moet het asiel, net als in 09_04, alle dieren en verblijven kunnen opvragen, filteren en de fiche en de details tonen, verblijven kunnen toevoegen, bijwerken en verwijderen, en dieren kunnen verhuizen. Daarnaast moet het:

1. een dier kunnen toevoegen en bijwerken;
2. bij elke fout in de invoer zien bij welk veld ze hoort.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_04. Alle endpoints blijven werken, met dezelfde routes. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_04.

Eén ding verandert voor elk endpoint dat een write-DTO ontvangt: de vorm van een <code style="color:#f08c00;font-weight:600">400</code>. Vanaf deze oefening geeft je API, zoals les 10, een lijst fouten per veld:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Naam": [ "Een verblijf moet een naam hebben." ]
  },
  "traceId": "00-…-01"
}
```

De `traceId` is bij elk verzoek anders. In de testscenario's staat daarom enkel wat er in `errors` hoort. Een <code style="color:#f08c00;font-weight:600">404</code> blijft zonder body, zoals in de schoolopgaven.

> [!NOTE]
> Endpoints zonder write-DTO houden hun <code style="color:#f08c00;font-weight:600">400</code> met één zin, zoals <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">dieren/<span style="color:#e64980"><b>{id}</b></span>/verblijf/<span style="color:#e64980"><b>{verblijfId}</b></span></code>. Daar komt de fout niet uit de invoer van een formulier, maar uit de toestand van je database.

---

### 2. Data Annotations op de write-DTO van een verblijf

Zet op de write-DTO van een verblijf uit 09_04 deze regels, met deze teksten:

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `naam` | verplicht, niet leeg | <code style="color:#845ef7">Een verblijf moet een naam hebben.</code> |
| `naam` | hoogstens 30 tekens | <code style="color:#845ef7">De naam van een verblijf telt hoogstens 30 tekens.</code> |
| `capaciteit` | van 1 tot en met 50 | <code style="color:#845ef7">Een verblijf heeft plaats voor 1 tot 50 dieren.</code> |

Haal daarna de `if` op de naam weg uit je controller: die controle doet je write-DTO nu, nog voor je methode start. De grens van 30 tekens is die van je kolom in de database.

> [!TIP]
> Je leerboek toont alle Data Annotations die je nodig hebt in hoofdstuk 33 van Boek 1, en bouwt ze stap voor stap in les 10 van Boek 2.

---

### 3. Een dier toevoegen

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">dieren</code> voegt een dier toe. De body is een nieuwe write-DTO met enkel deze velden, en deze regels:

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `naam` | verplicht, hoogstens 50 tekens | <code style="color:#845ef7">Een dier moet een naam hebben.</code> en <code style="color:#845ef7">De naam van een dier telt hoogstens 50 tekens.</code> |
| `soort` | verplicht, hoogstens 30 tekens | <code style="color:#845ef7">Een dier moet een soort hebben.</code> en <code style="color:#845ef7">De soort telt hoogstens 30 tekens.</code> |
| `leeftijdInJaren` | van 0 tot en met 40 | <code style="color:#845ef7">Een leeftijd ligt tussen 0 en 40 jaar.</code> |
| `isGechipt` | geen regel | |
| `verblijfId` | minstens 1 | <code style="color:#845ef7">Kies een verblijf.</code> |

Bij geldige invoer maak je van de write-DTO een dier met `Adapt<T>()`, bewaar je het, en geef je <code style="color:#37b24d;font-weight:600">201</code> terug met de read-DTO van het dier uit 09_04. De header `location` wijst naar <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">dieren/<span style="color:#e64980"><b>{id}</b></span></code> van het nieuwe dier. Een Id in de body negeert je API.

> [!IMPORTANT]
> Laat de client `isGechipt` weg, dan wordt het `false`. Een `bool` heeft altijd een waarde, net als een getal. Voor het asiel is dat goed: een dier is niet gechipt tot iemand het zegt.

> [!WARNING]
> Krijg je bij je eerste POST een <code style="color:#f03e3e;font-weight:600">500</code> met *23505* en *duplicate key*? Je write-DTO heeft geen Id, en dan kiest de database het nummer. De teller van PostgreSQL kent de nummers niet die je API in 06_04 en 07_04 zelf koos. Geef het nieuwe dier daarom ook hier de hoogste Id plus één, zoals in 07_04.

---

### 4. Eigen controles: wat enkel de database weet

Of het verblijf bestaat en of er nog plaats is, kan een Data Annotation niet weten. Dat kijk je zelf na, in een private methode in je controller, zoals in les 10:

- Bestaat het verblijf niet, dan voeg je met `ModelState.AddModelError()` een fout toe bij `VerblijfId`, met <code style="color:#845ef7">We vonden geen verblijf met Id <span style="color:#e64980"><b>{verblijfId}</b></span>.</code>
- Bestaat het wel, maar wonen er al zoveel dieren als de capaciteit, dan voeg je een fout toe bij `VerblijfId`, met <code style="color:#845ef7">Dit verblijf is vol.</code>
- Daarna geeft je methode `ValidationProblem(ModelState)` terug als `ModelState` niet geldig is. Er wordt dan niets bewaard.

> [!TIP]
> Gebruik `ExistsAsync` van je generieke repository, die je sinds 07_04 hebt.

---

### 5. Een dier bijwerken

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">dieren/<span style="color:#e64980"><b>{id}</b></span></code> werkt een dier bij, met dezelfde write-DTO als punt 3.

- Bestaat het dier niet, dan geeft je API <code style="color:#f08c00;font-weight:600">404</code>, zonder body.
- Daarna dezelfde eigen controles als bij de POST, met één verschil: blijft het dier in hetzelfde verblijf, dan neemt het daar geen nieuwe plaats in. Een vol verblijf is dan geen fout.
- Bij geldige invoer kopieer je de write-DTO in het dier dat je net ophaalde, met `Adapt(bestaand)`, bewaar je, en geef je <code style="color:#37b24d;font-weight:600">204</code> terug.

Het Id in de route bepaalt welk dier je bijwerkt. Een Id in de body verandert niets.

> [!WARNING]
> Maak je in een PUT een nieuw dier met `Adapt<Dier>()`, dan krijg je <code style="color:#37b24d;font-weight:600">204</code>, maar bewaart `SaveChangesAsync` niets: de context kent dat nieuwe object niet. Je leerboek legt het verschil uit in les 09 van Boek 2 en 43.

---

### 6. Alles samen: een verblijf vullen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een verblijf loopt vol via de API, en daarna mag enkel een dier dat er al woont nog bijgewerkt worden zonder te verhuizen. Zo komen alle stukken samen: je Data Annotations, je eigen controles, `Adapt<T>()` en `Adapt(bestaand)`, en de details uit 09_04.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk verblijf 2 bij met een lege naam, een capaciteit van 4 en in gebruik sinds `2012-04-01T00:00:00Z`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Naam`: <code style="color:#845ef7">Een verblijf moet een naam hebben.</code> Werk het bij met de naam `Hondenren` en een capaciteit van `0`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met een fout bij `Capaciteit`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/2</code> geeft nog altijd capaciteit 4.
2. Voeg dit dier toe. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met `{ "id": 7, "naam": "Pluis", "soort": "konijn", "leeftijdInJaren": 1, "isGechipt": false, "verblijfId": 3 }`. De header `location` eindigt op `dieren/7`.

   ```json
   {
     "id": 99,
     "naam": "Pluis",
     "soort": "konijn",
     "leeftijdInJaren": 1,
     "verblijfId": 3,
     "verblijf": { "naam": "Vals verblijf", "capaciteit": 50 }
   }
   ```

3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/3/details</code> geeft `"aantalDieren": 2` en `"vrijePlaatsen": 3`.
4. Voeg hetzelfde dier toe, maar met een lege soort en `"leeftijdInJaren": -1`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met twee velden in `errors`: `Soort` en `LeeftijdInJaren`. Voeg het toe met `"verblijfId": 99`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `VerblijfId`: <code style="color:#845ef7">We vonden geen verblijf met Id 99.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> dieren</code> geeft zeven dieren.
5. Voeg deze twee katten toe aan verblijf 5. Je krijgt telkens <code style="color:#37b24d;font-weight:600">201</code>, met de Id's 8 en 9.

   ```json
   { "naam": "Mimi", "soort": "kat", "leeftijdInJaren": 3, "isGechipt": true, "verblijfId": 5 }
   ```

   ```json
   { "naam": "Tijger", "soort": "kat", "leeftijdInJaren": 5, "isGechipt": true, "verblijfId": 5 }
   ```

6. Voeg een derde kat toe aan verblijf 5, met de naam `Snuf`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `VerblijfId`: <code style="color:#845ef7">Dit verblijf is vol.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/5/details</code> geeft `"aantalDieren": 2` en `"vrijePlaatsen": 0`.
7. Werk dier 8 bij met de body van `Mimi`, maar met `"leeftijdInJaren": 4` en `"id": 1`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>: verblijf 5 is vol, maar Mimi woont er al. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> dieren/8</code> toont leeftijd 4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> dieren/1</code> is niet veranderd.
8. Werk dier 7 bij met de body uit stap 2, maar met `"verblijfId": 5`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `VerblijfId`: <code style="color:#845ef7">Dit verblijf is vol.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> dieren/7</code> geeft nog altijd `"verblijfId": 3`.
9. Werk dier 99 bij met de body uit stap 2. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>, zonder body.
10. Verhuis dier 7 naar verblijf 5 met <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>PUT</b> dieren/7/verblijf/5</code>. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Dit verblijf is vol.</code>, als één zin, zoals in 07_04.
