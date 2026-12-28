# Examenoefening 04 — Rijschool

**HOOFDSTUK 01 TOT 11 IN ÉÉN KEER · EXAMENSIMULATIE VOOR JANUARI · OP TIJD: 160 MINUTEN · V1**

Dit is een opgave zoals je ze in januari kan krijgen: alles van les 01 tot en met 11, en van les 11 enkel wat vóór TDD komt. Er is geen checklist. Zet een wekker op 160 minuten, en werk met de fases van het stappenplan in Boek 3. Open de eindcontrole pas als de tijd om is.

## Startbestanden

Je gaat zelf een volledig nieuw project moeten aanmaken. Noem dit project `ExamenRijschool`.

De startbestanden vind je in de map `Startbestanden`: de docker file voor je database, en de seed data voor je modellen. De handleiding neem je van je tussentijds examen, `Installatie Docker.docx`, met aangepaste namen.

Zorg ervoor dat je examen is opgemaakt zoals gezien tijdens de les.

## Opmaak datamodel

In dit project gaan we werken met leerlingen, instructeurs en voertuigen. Elke leerling heeft maar één instructeur. En één instructeur begeleidt meerdere leerlingen. Een instructeur rijdt met meerdere voertuigen, maar een voertuig wordt ook door meerdere instructeurs gebruikt. Maak hiervoor de nodige modellen aan en zet de nodige relaties.

- Opmaak Leerling: Id (Int), Naam (String), Voornaam (String), Email (String), Geboortedatum (DateTime)
- Opmaak Instructeur: Id (Int), Naam (String), Voornaam (String), Email (String), Uurloon (Decimal)
- Opmaak Voertuig: Id (Int), Merk (String), Model (String), Nummerplaat (String), Transmissie (String)

LET OP de relaties zijn hier nog niet aan toegevoegd.

## Repositories en Unit of Work

- Werk met één generieke repository, met de interface `IModel` en de methodes `ExistsAsync` en `GetExistingIdsAsync`, zoals in les 07.
- Maak een specifieke repository enkel voor een model dat meer nodig heeft dan de standaardbewerkingen.
- Zet alle repositories achter één Unit of Work. Geen enkele controller kent je context of een repository rechtstreeks.

## Controllers

Onderstaande puntjes moeten allemaal mogelijk zijn in Scalar:

- Zorg dat je een lijst van alle instructeurs, leerlingen en voertuigen kan opvragen.
- Zorg dat je een instructeur, leerling en voertuig kan opvragen, toevoegen, aanpassen en verwijderen. (Opvragen moet met de Id gebeuren)
- Zorg ervoor wanneer er een instructeur, leerling of voertuig verwijderd wordt dat er geen corrupte data in de database kan geraken.
- Zorg ervoor dat je de leerlingen ook kan opvragen aan de hand van hun naam.
- Zorg dat je de details van een instructeur kan opvragen: het aantal leerlingen dat hij begeleidt, en de voertuigen waarmee hij rijdt. Dat gebeurt met één query.

Als je klaar bent, toont Scalar deze routes:

| Controller | Routes |
|---|---|
| Instructeur | `/api/Instructeur` (GET, POST), `/api/Instructeur/{id}` (GET, PUT, DELETE) en `/api/Instructeur/{id}/details` (GET) |
| Leerling | `/api/Leerling` (GET, POST) en `/api/Leerling/{id}` (GET, PUT, DELETE) |
| Voertuig | `/api/Voertuig` (GET, POST) en `/api/Voertuig/{id}` (GET, PUT, DELETE) |

Hoe je het zoeken op naam bereikbaar maakt, kies je zelf.

## DTO's

Geen enkele actie geeft of ontvangt nog rechtstreeks een model. Gebruik Mapster, en deze DTO's, met uitsluitend de genoemde properties:

| DTO | Properties |
|---|---|
| `InstructeurDto` | `Id` (`int`), `Naam` (`string`), `Voornaam` (`string`), `Email` (`string`) |
| `LeerlingDto` | `Id` (`int`), `Naam` (`string`), `Voornaam` (`string`), `Email` (`string`), `Geboortedatum` (`DateTime`), `InstructeurId` (`int`), `InstructeurNaam` (`string`) |
| `VoertuigDto` | `Id` (`int`), `Merk` (`string`), `Model` (`string`), `Nummerplaat` (`string`), `Transmissie` (`string`) |
| `InstructeurDetailsDto` | `Id` (`int`), `Naam` (`string`), `Voornaam` (`string`), `AantalLeerlingen` (`int`), `Voertuigen` (lijst van `VoertuigDto`) |
| `InstructeurWriteDto` | `Naam`, `Voornaam`, `Email`, `Uurloon` |
| `LeerlingWriteDto` | `Naam`, `Voornaam`, `Email`, `Geboortedatum`, `InstructeurId` |
| `VoertuigWriteDto` | `Merk`, `Model`, `Nummerplaat`, `Transmissie` |

- Het uurloon van een instructeur is interne informatie: het staat in geen enkel antwoord.
- `InstructeurNaam` is de naam van de instructeur van de leerling, in elk antwoord met een `LeerlingDto`.
- Een Id in de body verandert niets: een nieuw item krijgt de hoogste Id plus één.

## Validatie

Gebruik Data Annotations op de write-DTO's:

- `Naam` en `Voornaam` zijn verplicht, en tellen hoogstens 50 tekens;
- `Email` is verplicht, telt hoogstens 100 tekens, en is een geldig e-mailadres;
- `Uurloon` ligt tussen 15 en 100;
- `Merk`, `Model` en `Transmissie` zijn verplicht, en tellen hoogstens 30 tekens. `Nummerplaat` is verplicht, en telt hoogstens 10 tekens;
- `InstructeurId` is positief.

De teksten bij een fout kies je zelf.

Voer daarnaast bij een leerling handmatige validatie uit, met een fout in `ModelState` bij het juiste veld:

- de instructeur bestaat;
- een instructeur begeleidt hoogstens drie leerlingen. Bij een PUT telt de leerling zelf niet mee als hij al bij die instructeur is;
- de geboortedatum is ingevuld.

Bij een mislukte validatie geeft de API status `400`, met `ValidationProblem()`, en verandert er niets. Bij een aanvraag die zowel een Id die niet bestaat als ongeldige invoer heeft, geeft de API `404`.

## Unit tests

Voeg aan je solution een testproject `ExamenRijschool.Tests` toe, met NUnit en Moq. Schrijf in een testklasse `LeerlingControllerTests` minstens deze vijf tests:

1. een leerling die bestaat, geeft `200`, met de naam van zijn instructeur;
2. een leerling die niet bestaat, geeft `404`;
3. een nieuwe leerling bij een instructeur die niet bestaat, geeft `400`, en er wordt niets bewaard;
4. een nieuwe leerling bij een instructeur met drie leerlingen geeft `400`, en er wordt niets bewaard;
5. een geldige nieuwe leerling wordt één keer bewaard, en geeft `201`.

Test-Driven Development hoort niet bij het examen.

## Indienen

Pak de map van je solution in, met het testproject erbij, en upload ze.

<<<pagina>>>

## Eindcontrole in Scalar — pas openen als de tijd om is

Begin met een database die enkel de startgegevens bevat. Wat elke stap precies teruggeeft, staat daarna onder *Verwachte uitkomsten*.

1. De solution bouwt zonder fouten, en zonder waarschuwing CS8603. Elke methode met `async` heeft ook een `await`.
2. In je map `Migrations` staat precies één migratie.
3. De drie lijsten geven 4 instructeurs, 6 leerlingen en 4 voertuigen. Nergens staat `uurloon`.
4. `GET /api/Leerling/1` toont leerling 1, met `"instructeurNaam": "Claes"`.
5. Een Id die niet bestaat, geeft bij GET, PUT en DELETE een 404. Ook een PUT met een lege naam op Id 99 geeft 404.
6. De details van instructeur 1 tonen 3 leerlingen en 2 voertuigen. In je terminal staat één query.
7. Een nieuwe leerling bij instructeur 1 geeft 400: hij begeleidt er al drie. Bij instructeur 99 ook 400. Er komt geen leerling bij.
8. Een nieuwe leerling met een lege naam en een fout e-mailadres geeft 400, met een fout bij `Naam` en bij `Email`.
9. Een geldige nieuwe leerling bij instructeur 4 geeft 201, met Id 7 en `"instructeurNaam": "Lambrecht"`.
10. Leerling 2 bijwerken, met zijn eigen instructeur 1 en een ander e-mailadres, geeft 204. Leerling 3 naar instructeur 1 verhuizen geeft 400.
11. Zoek op de naam `peeters`: je krijgt twee leerlingen.
12. Verwijder voertuig 4: het lukt. Verwijder instructeur 3: er blijft geen corrupte data achter. Verwijder daarna leerling 6 en instructeur 3: het lukt, en er blijft geen rij achter in de tussentabel die naar instructeur 3 wijst.
13. In de Test Explorer zijn alle tests groen. Haal de controle op drie leerlingen weg uit je controller: test 4 wordt rood. Zet ze terug.

**Hoeveel haalde je?** Tel de stappen die lukken. Minder dan negen: maak de oefeningen 10_07 en 11_07 opnieuw, met het stappenplan uit Boek 3 ernaast. Negen of meer: herhaal deze oefening over een week, en mik op 140 minuten.

<<<pagina>>>

## Verwachte uitkomsten

Zo ziet het eruit als een fase gelukt is. Leg je eigen scherm ernaast. De Scalar-schermen en de Test Explorer zijn nagebouwd: je poort, je kleuren, je tijden en de volgorde van de routes kunnen bij jou anders zijn.

Waar je zelf iets kiest, kan je uitkomst afwijken zonder dat het fout is:

- **De volgorde van de velden** in je JSON volgt de volgorde in je DTO.
- **De volgorde in een lijst** volgt je `OrderBy`. De opgave vraagt geen volgorde. Hieronder staan de lijsten op Id.
- **Je eigen teksten** bij een 404 of in `errors` hebben je eigen woorden.
- **De namen van de tabellen** kies je zelf. Hier staan ze in het meervoud, zoals in de les.

### Fase 1 · Opzetten

**`docker compose up -d`**, in de map `Startbestanden`. De eerste keer haalt Docker eerst de images op. Daarna zie je ongeveer dit:

```text
[+] Running 4/4
 ✔ Network startbestanden_default                         Created
 ✔ Volume "startbestanden_postgres_data_examenrijschool"  Created
 ✔ Container examenrijschool_container                    Started
 ✔ Container pgadmin_container_ExamenRijschool            Started
```

**Bouwen** in Visual Studio:

```text
========== Build: 1 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
```

**Scalar** opent, nog zonder routes:

![Scalar zonder routes](Afbeeldingen/Scalar_leeg.png)

### Fase 3 · Database

**`Update-Database`** eindigt zo:

```text
Build started...
Build succeeded.
…
Applying migration '20270105093512_InitialCreate'.
…
Done.
```

**In je migratie** staat bij elke vreemde sleutel het verwijdergedrag dat je koos. Voor de leerlingen ziet dat er bijvoorbeeld zo uit:

```cs
table.ForeignKey(
    name: "FK_Leerlingen_Instructeurs_InstructeurId",
    column: x => x.InstructeurId,
    principalTable: "Instructeurs",
    principalColumn: "Id",
    onDelete: ReferentialAction.Restrict);   // of Cascade
```

**In pgAdmin**, onder *Schemas › public › Tables*:

| Tabel | Kolommen | Rijen |
|---|---|---|
| `__EFMigrationsHistory` | `MigrationId`, `ProductVersion` | 1 |
| `Instructeurs` | `Id`, `Naam`, `Voornaam`, `Email`, `Uurloon` | 4 |
| `Leerlingen` | `Id`, `Naam`, `Voornaam`, `Email`, `Geboortedatum`, `InstructeurId` | 6 |
| `Voertuigen` | `Id`, `Merk`, `Model`, `Nummerplaat`, `Transmissie` | 4 |
| `InstructeurVoertuigen` | `Id`, `InstructeurId`, `VoertuigId` | 6 |

Een navigation property is geen kolom. Zie je een kolom `Instructeur` of `Leerlingen`, dan klopt er iets niet in je model.

### Fase 4 · Repositories en Unit of Work

Bouwen geeft dezelfde regel als in fase 1. In de *Error List* staat geen enkele CS8603 of CS7036. Kijk zelf na of elke methode met `async` ook een `await` heeft: .NET 10 waarschuwt daar niet meer voor. `Program.cs` registreert enkel je context en je Unit of Work:

```cs
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

### Fase 5 · Scalar met alle routes

![Scalar met alle routes](Afbeeldingen/Scalar_alle_routes.png)

Zoek je op naam met een parameter uit de query string, dan zie je de route met `naam` niet: je zoekt dan via `GET /api/Leerling?naam=…`.

### Fase 5b · De tests

Na *Run All* in de Test Explorer:

![De Test Explorer na Run All](Afbeeldingen/TestExplorer.png)

De namen van je tests kies je zelf. Bouwen geeft nu twee projecten:

```text
========== Build: 2 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
```

### Eindcontrole, stap voor stap

Elk verzoek doe je in Scalar. Begin met een database die enkel de startgegevens bevat, en doe de stappen in deze volgorde: elke stap gaat verder op de vorige.

#### Stap 1 en 2 · Bouwen en één migratie

Zie fase 4 en fase 5b: nul fouten, ook in je testproject. In je map `Migrations` staan twee bestanden met `InitialCreate` in de naam, en één `…ModelSnapshot.cs`.

#### Stap 3 · De drie lijsten

| Verzoek | Status | Aantal |
|---|---|---|
| `GET /api/Instructeur` | 200 OK | 4 |
| `GET /api/Leerling` | 200 OK | 6 |
| `GET /api/Voertuig` | 200 OK | 4 |

Eén instructeur uit de lijst, zonder uurloon:

```json
{
  "id": 1,
  "naam": "Claes",
  "voornaam": "Marc",
  "email": "marc.claes@rijschool.be"
}
```

#### Stap 4 · Een leerling met de naam van zijn instructeur

`GET /api/Leerling/1` geeft **200 OK**:

```json
{
  "id": 1,
  "naam": "Peeters",
  "voornaam": "Lotte",
  "email": "lotte.peeters@mail.com",
  "geboortedatum": "2007-03-12T00:00:00Z",
  "instructeurId": 1,
  "instructeurNaam": "Claes"
}
```

Is `instructeurNaam` leeg, dan laadt je repository de instructeur niet mee. Dat is les 08: `Include`.

#### Stap 5 · Een Id die niet bestaat

`GET /api/Leerling/99`, `PUT /api/Leerling/99` en `DELETE /api/Leerling/99` geven **404 Not Found**. Ook deze PUT geeft 404, en niet 400:

```json
{
  "naam": "",
  "voornaam": "Lien",
  "email": "lien.smets@mail.com",
  "geboortedatum": "2007-12-01T00:00:00Z",
  "instructeurId": 4
}
```

Krijg je hier 400, dan staat de automatische 400 van `[ApiController]` nog aan.

#### Stap 6 · De details van een instructeur

`GET /api/Instructeur/1/details` geeft **200 OK**:

```json
{
  "id": 1,
  "naam": "Claes",
  "voornaam": "Marc",
  "aantalLeerlingen": 3,
  "voertuigen": [
    { "id": 1, "merk": "Volkswagen", "model": "Polo", "nummerplaat": "1-ABC-123", "transmissie": "Manueel" },
    { "id": 2, "merk": "Toyota", "model": "Yaris", "nummerplaat": "1-DEF-456", "transmissie": "Automaat" }
  ]
}
```

In je terminal staat bij dit verzoek één query: de instructeur, met zijn leerlingen en zijn voertuigen via de tussentabel, met `Include` en `ThenInclude`.

![Een antwoord in Scalar](Afbeeldingen/Scalar_antwoord.png)

#### Stap 7 · Een instructeur die vol zit, of niet bestaat

`POST /api/Leerling`, met deze body:

```json
{
  "naam": "Smets",
  "voornaam": "Lien",
  "email": "lien.smets@mail.com",
  "geboortedatum": "2007-12-01T00:00:00Z",
  "instructeurId": 1
}
```

Je krijgt **400 Bad Request**, met een fout bij `InstructeurId`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "InstructeurId": [ "Instructeur 1 begeleidt al drie leerlingen." ]
  },
  "traceId": "00-…-01"
}
```

Met `"instructeurId": 99` krijg je ook 400, met een fout bij `InstructeurId`, en geen 500. `GET /api/Leerling` geeft nog altijd 6 leerlingen.

#### Stap 8 · Data Annotations

Dezelfde body, met `"naam": ""`, `"email": "lien.smets"` en `"instructeurId": 4`, geeft **400 Bad Request**, met twee velden in `errors`:

```json
"errors": {
  "Naam": [ "Een leerling moet een naam hebben." ],
  "Email": [ "Dat is geen geldig e-mailadres." ]
}
```

#### Stap 9 · Een geldige leerling toevoegen

De body uit stap 7, met `"instructeurId": 4`. Je krijgt **201 Created**, met in de headers:

```text
location: https://localhost:7193/api/Leerling/7
```

En in de body:

```json
{
  "id": 7,
  "naam": "Smets",
  "voornaam": "Lien",
  "email": "lien.smets@mail.com",
  "geboortedatum": "2007-12-01T00:00:00Z",
  "instructeurId": 4,
  "instructeurNaam": "Lambrecht"
}
```

Krijg je een **500** met *23505: duplicate key*, dan bewaart je API een Id die al bestaat: de Id uit de body, of een nummer van de database nadat je eerder zelf nummers koos. Geef elk nieuw item de hoogste Id plus één, zoals de opgave vraagt.

#### Stap 10 · Leerlingen bijwerken

`PUT /api/Leerling/2`, met zijn eigen instructeur:

```json
{
  "naam": "Janssens",
  "voornaam": "Arne",
  "email": "arne.janssens@rijles.be",
  "geboortedatum": "2006-11-02T00:00:00Z",
  "instructeurId": 1
}
```

Je krijgt **204 No Content**: instructeur 1 heeft drie leerlingen, maar leerling 2 is er al één van. `GET /api/Leerling/2` toont het nieuwe e-mailadres.

`PUT /api/Leerling/3`, met haar eigen gegevens en `"instructeurId": 1`, geeft **400 Bad Request**, met een fout bij `InstructeurId`. Leerling 3 hoort nog altijd bij instructeur 2.

#### Stap 11 · Zoeken op naam

`GET /api/Leerling/naam/peeters`, of `GET /api/Leerling?naam=peeters`, wat je ook koos. Je krijgt **200 OK** met de leerlingen 1 en 4, met `"instructeurNaam": "Claes"` en `"instructeurNaam": "Vermeulen"`. Een naam die niet bestaat, geeft **200 OK** met `[]`.

#### Stap 12 · Verwijderen zonder corrupte data

`DELETE /api/Voertuig/4` geeft **204 No Content**: niemand rijdt ermee.

`DELETE /api/Instructeur/3` geeft, naargelang wat je koos:

| Je koos | Status | Wat er overblijft |
|---|---|---|
| weigeren, en je controller kijkt vooraf | 400 Bad Request, met je melding | alles: instructeur 3 staat er nog, net als leerling 6 |
| mee verwijderen | 204 No Content | instructeur 3 is weg, leerling 6 ook, en de rijen 5 en 6 in de tussentabel |
| weigeren, maar je controller kijkt niet | 500, met *23503: foreign key* | alles staat er nog, maar de client krijgt een crash: dit is fout |

Koos je weigeren: `DELETE /api/Leerling/6`, en daarna `DELETE /api/Instructeur/3`, geven elk **204 No Content**. In pgAdmin zijn de rijen 5 en 6 weg uit `InstructeurVoertuigen`. Krijg je een 500 met *23503*, dan staat de relatie met de tussentabel op weigeren, en ruimt niemand de koppelingen op.

#### Stap 13 · De tests breken

Zet de controle op drie leerlingen in commentaar, en klik op *Run All*. Je ziet één rode test, met in de details ongeveer:

```text
Expected: instance of <Microsoft.AspNetCore.Mvc.ObjectResult>
But was:  <Microsoft.AspNetCore.Mvc.CreatedAtActionResult>
```

Of, als je test eerst `Verify` doet:

```text
Moq.MockException : Expected invocation on the mock should never have been performed, but was 1 times: u => u.SaveChangesAsync()
```

Zet de controle terug: alles is weer groen. Een test die nooit rood kan worden, bewijst niets.
