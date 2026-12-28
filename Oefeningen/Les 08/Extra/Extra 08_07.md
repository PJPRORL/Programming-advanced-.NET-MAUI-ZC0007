# 08_07

<b>Hoofdstuk 08</b> &nbsp;·&nbsp; Include en ThenInclude, in examenstijl &nbsp;·&nbsp; Herstelplaats &nbsp;·&nbsp; examenstijl &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je gespecialiseerde repository-methodes schrijven die met `Include` en `ThenInclude` gerelateerde gegevens in één query ophalen, tot drie niveaus diep. Zoals op het examen: één opgave, in de stijl van de schoolopgaven 8.1 tot 8.4.

Je leert je Unit of Work een specifieke repository laten teruggeven waar eerst een generieke stond, en de JSON-serializer circulaire referenties laten negeren.

Daarnaast zie je in je terminal het N+1-probleem: hoeveel query's een verzoek kost zonder `Include`, en hoeveel met.

## 

## Opdracht

De balie wil bij een herstelling meteen zien wie eraan werkt, en welke onderdelen erin gaan, met hun naam en hun prijs. En een technieker wil zijn werkbon: al zijn herstellingen, elk met de onderdelen erin. Vandaag stuurt de balie daarvoor drie of meer verzoeken, en puzzelt ze de stukken zelf samen.

Jouw taak is om je repositories uit te breiden met methodes die gerelateerde gegevens meteen mee ophalen, en drie endpoints te maken die ze teruggeven.

Via de API moet een medewerker, net als in 07_07, de herstellingen en de onderdelen beheren, opvragen en de cijfers zien. Daarnaast moet hij:

1. één herstelling kunnen opvragen met haar technieker;
2. één herstelling kunnen opvragen met haar technieker en al haar onderdelen;
3. de werkbon van een technieker kunnen opvragen: de technieker met al zijn herstellingen en hun onderdelen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 07_07. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde statuscodes en dezelfde JSON. Daar blijven de navigation properties `null`: enkel de nieuwe endpoints vullen ze.

Je modellen en je database veranderen niet. De startgegevens blijven die van 06_07. Zoals in de schoolopgaven: routes zonder `api/`, en een <code style="color:#f08c00;font-weight:600">404</code> zonder body.

---

### 2. Het ERD

Maak in de map van je project een bestand `ERD.md`. Beschrijf daarin elke relatie van je database met haar cardinaliteiten, zoals het ERD in les 08: één regel per relatie, met een korte uitleg. Je database heeft drie relaties. De laatste twee vormen samen de veel-op-veel-relatie tussen herstellingen en onderdelen.

---

### 3. Circulaire referenties negeren

Stel in `Program.cs` de JSON-serializer zo in dat hij circulaire referenties negeert, zoals de schoolopgave 8.4:

```csharp
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
```

> [!WARNING]
> Les 08 noemt dit zelf een tijdelijke oplossing: op het examen volstaat ze niet. In 09_07 haal je deze instelling weer weg.

---

### 4. Eerst zonder Include: het N+1-probleem

Zoals de schoolopgave 8.1 begint, bouw je <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/<span style="color:#e64980"><b>{id}</b></span>/details</code> eerst zonder `Include`. Haal de herstelling op met `GetByIdAsync`, en daarna haar technieker met `_uow.TechniekerRepository.GetByIdAsync(herstelling.TechniekerId)`, en geef de herstelling terug. Bestaat de herstelling niet, geef dan <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body.

Vraag herstelling 1 op, en kijk in je terminal. Je ziet twee query's: één voor de herstelling, één voor de technieker. En toch staat de technieker in je JSON, ook al zette je hem nergens in `herstelling.Technieker`.

> [!NOTE]
> Entity Framework Core koppelt objecten die het in hetzelfde verzoek volgt zelf aan elkaar. Dat heet *fix-up*. Het kost wel een query per object dat je zo ophaalt. Voor een lijst van tien herstellingen met hun technieker zijn dat één query voor de lijst, en tien voor de techniekers: het N+1-probleem.

Noteer in je `ERD.md`, onder je relaties, hoeveel query's <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1/details</code> nu kost. Herschrijf het endpoint daarna met de methode uit punt 5, en noteer het aantal opnieuw.

---

### 5. De repository-methodes

Breid `IHerstellingRepository` uit met twee methodes, en implementeer ze in `HerstellingRepository`:

| Methode | Parameters | Geeft terug |
|---------|------------|-------------|
| `GetHerstellingMetTechniekerAsync` | `int id` | `Task<Herstelling?>` |
| `GetHerstellingMetDetailsAsync` | `int id` | `Task<Herstelling?>` |

Maak een nieuwe interface `ITechniekerRepository`, die overerft van `IGenericRepository<Technieker>`, en een klasse `TechniekerRepository`, die overerft van `GenericRepository<Technieker>`:

| Methode | Parameters | Geeft terug |
|---------|------------|-------------|
| `GetTechniekerMetHerstellingenAsync` | `int techniekerId` | `Task<Technieker?>` |

Wat elke methode meelaadt, in één query:

| Methode | Laadt mee |
|---------|-----------|
| `GetHerstellingMetTechniekerAsync` | de technieker van de herstelling, met `Include` |
| `GetHerstellingMetDetailsAsync` | de technieker, en alle herstelonderdelen van de herstelling, elk met zijn onderdeel, met `Include` en `ThenInclude` |
| `GetTechniekerMetHerstellingenAsync` | alle herstellingen van de technieker, elk met al haar herstelonderdelen, elk met zijn onderdeel: drie niveaus diep, met `Include` en twee keer `ThenInclude` |

De repositories moeten:

- de `protected _context` uit de basisklasse gebruiken, en de standaardbewerkingen niet opnieuw schrijven;
- `null` teruggeven als de herstelling of de technieker niet bestaat: de <code style="color:#f08c00;font-weight:600">404</code> hoort in de controller, niet in de repository;
- een lege lijst teruggeven als er niets mee te laden valt, geen `null`;
- `Include` gebruiken vóór `FirstOrDefaultAsync`. `FindAsync` kan geen `Include`.

Pas daarna `IUnitOfWork` en `UnitOfWork` aan: `TechniekerRepository` is voortaan een `ITechniekerRepository`, zoals de schoolopgave 8.4 de klanten een specifieke repository geeft. Pas in `UnitOfWork` het privé veld en de regel met `??=` aan.

> [!WARNING]
> Een relatie die je vergeet mee te laden, geeft geen fout: de navigation property blijft gewoon `null`. Kijk na elk endpoint of alles wat je verwacht, ook echt in je JSON staat.

---

### 6. Een herstelling met haar technieker en haar onderdelen

| Methode en route | Gedrag |
| --- | --- |
| <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/<span style="color:#e64980"><b>{id}</b></span>/details</code> | <code style="color:#37b24d;font-weight:600">200 OK</code> met de herstelling en haar technieker, via `GetHerstellingMetTechniekerAsync`, of <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body |
| <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/<span style="color:#e64980"><b>{id}</b></span>/volledig</code> | <code style="color:#37b24d;font-weight:600">200 OK</code> met de herstelling, haar technieker, en al haar herstelonderdelen met hun onderdeel, via `GetHerstellingMetDetailsAsync`, of <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body |

Elk endpoint schrijft bij elk verzoek een logbericht van niveau `Information`, en een logbericht van niveau `Warning` als de herstelling niet bestaat. Een herstelling zonder onderdelen geeft `"herstelOnderdelen": []`.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/6/volledig</code> geeft als resultaat:

```json
{
  "id": 6,
  "klantNaam": "Willems",
  "toestel": "Desktop",
  "probleem": "Ventilator maakt lawaai",
  "status": "In behandeling",
  "kostprijs": 35.5,
  "techniekerId": 2,
  "technieker": {
    "id": 2,
    "naam": "Nora Aerts",
    "specialisatie": "Desktops",
    "inDienstSinds": "2021-09-15T00:00:00Z",
    "herstellingen": [null]
  },
  "herstelOnderdelen": [
    {
      "id": 4,
      "herstellingId": 6,
      "herstelling": null,
      "onderdeelId": 5,
      "onderdeel": { "id": 5, "naam": "Thermische pasta", "beschrijving": null, "prijs": 7.50, "herstelOnderdelen": [null] },
      "aantal": 0.5
    },
    {
      "id": 5,
      "herstellingId": 6,
      "herstelling": null,
      "onderdeelId": 4,
      "onderdeel": { "id": 4, "naam": "Ventilator 120 mm", "beschrijving": "Stil, 3 pinnen", "prijs": 12.25, "herstelOnderdelen": [null] },
      "aantal": 2
    }
  ]
}
```

De volgorde van de herstelonderdelen binnen een herstelling ligt niet vast.

> [!NOTE]
> Die `null` en `[null]` zijn geen fout. Ze wijzen naar een object dat al hoger in je JSON staat: `IgnoreCycles` schrijft het niet opnieuw uit, maar zet er `null`. In les 09 los je dat netter op, met DTO's.

---

### 7. Alles samen: de werkbon van een technieker

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">techniekers/<span style="color:#e64980"><b>{id}</b></span>/werkbon</code>

Zoek de technieker met al zijn herstellingen, hun herstelonderdelen en hun onderdelen in één query, via `_uow.TechniekerRepository.GetTechniekerMetHerstellingenAsync(id)`.

- De technieker bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body, met een logbericht van niveau `Warning`.
- Anders: <code style="color:#37b24d;font-weight:600">200 OK</code> met de technieker en al zijn herstellingen, elk met haar herstelonderdelen en hun onderdeel. Een technieker zonder herstellingen heeft `"herstellingen": []`, geen <code style="color:#f08c00;font-weight:600">404</code>.

Het endpoint schrijft bij elk verzoek een logbericht van niveau `Information`.

> [!IMPORTANT]
> Je API stuurt voor dit verzoek precies één query naar de database. Kijk in je terminal: Entity Framework Core toont elke query die het uitvoert. Zonder `Include` zou de werkbon van technieker 1 één query kosten voor de technieker, één voor zijn herstellingen, één per herstelling voor haar herstelonderdelen, en één per herstelonderdeel voor zijn onderdeel.

#### Testscenario

Begin met een database die exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal.

1. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1/details</code> geeft herstelling 1 met technieker 1, `Sven Mertens`, met bij de technieker `"herstellingen": [null]`. `herstelOnderdelen` is `null`: die laadt dit endpoint niet mee. In je terminal staat één query.
2. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/6/volledig</code> geeft de JSON uit punt 6. In je terminal staat één query.
3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/4/volledig</code> geeft herstelling 4 met technieker 3, `Bram De Wilde`, en `"herstelOnderdelen": []`.
4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/99/details</code> en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/99/volledig</code> geven <code style="color:#f08c00;font-weight:600">404</code> zonder body.
5. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/1/werkbon</code> geeft technieker 1 met de herstellingen 1 en 3. Herstelling 1 heeft de herstelonderdelen 1, met onderdeel `Laptopscherm 15,6 inch`, en 2, met `Thermische pasta`. Herstelling 3 heeft herstelonderdeel 3, met `Laptopbatterij`. In je terminal staat één query.
6. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/4/werkbon</code> geeft technieker 4 met `"herstellingen": []`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/99/werkbon</code> geeft <code style="color:#f08c00;font-weight:600">404</code> zonder body.
7. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/1</code> geeft nog altijd `"technieker": null` en `"herstelOnderdelen": null`, net als in 07_07.
8. Registreer met het endpoint uit 07_07 een herstelling voor technieker 4, met één onderdeel: `{ "onderdeelId": 6, "aantal": 1 }`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met herstelling 7. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> techniekers/4/werkbon</code> geeft nu herstelling 7, met herstelonderdeel 8 en onderdeel `Laadpoort USB-C`.
9. Open je `ERD.md`. Staan de drie relaties erin, met aan beide kanten de juiste cardinaliteit? Staat het aantal query's van punt 4 erbij, voor en na `Include`?
