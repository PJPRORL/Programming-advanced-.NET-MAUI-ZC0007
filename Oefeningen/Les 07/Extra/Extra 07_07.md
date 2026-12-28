# 07_07

<b>Hoofdstuk 07</b> &nbsp;·&nbsp; Generieke repository en Unit of Work, in examenstijl &nbsp;·&nbsp; Herstelplaats &nbsp;·&nbsp; examenstijl &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je een bestaande API ombouwen naar een generieke repository met `IModel`, een specifieke repository waar je API meer vraagt, en een Unit of Work. Zoals op het examen: één opgave, in de stijl van de schoolopgaven 7.1 tot 7.4.

Je leert een volledige CRUD-controller bouwen die enkel via de Unit of Work met de database praat, en een herstelling met al haar onderdelen in één keer bewaren: alles of niets.

Daarnaast merk je dat de generieke repository je Id-probleem uit 04_07 niet oplost: de hoogste Id plus één blijft je eigen werk.

## 

## Opdracht

De herstelplaats wil haar onderdelen zelf beheren via de API: opvragen, toevoegen, aanpassen en verwijderen. En een technieker die een toestel binnenkrijgt, wil de herstelling en de onderdelen die hij al kent in één keer registreren. Lukt één onderdeel niet, dan mag er niets bewaard worden: geen halve herstelling.

Jouw taak is om je API om te bouwen naar een generieke repository en een Unit of Work, een controller voor de onderdelen te maken, en een endpoint dat een herstelling met haar onderdelen in één keer bewaart.

Via de API moet een medewerker, net als in 06_07, de herstellingen beheren, opvragen en de cijfers zien, en de techniekers opvragen. Daarnaast moet hij:

1. de onderdelen kunnen opvragen, toevoegen, aanpassen en verwijderen;
2. een herstelling met haar onderdelen in één verzoek kunnen registreren.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 06_07. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde statuscodes en dezelfde JSON. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_07.

Zoals in de schoolopgaven: routes zonder `api/`, in het meervoud, een <code style="color:#f08c00;font-weight:600">404</code> zonder body, en een Id die je API zelf berekent: de hoogste Id plus één, of 1 in een lege tabel.

---

### 2. IModel en de generieke repository

Maak in de map Models de interface `IModel`, en laat `Technieker`, `Herstelling`, `Onderdeel` en `HerstelOnderdeel` ze implementeren:

```csharp
namespace WebApi.Models;

public interface IModel
{
    int Id { get; set; }
}
```

Maak in de map Repositories de interface `IGenericRepository<TEntity>`. Neem ze letterlijk over:

```csharp
using WebApi.Models;

namespace WebApi.Repositories;

public interface IGenericRepository<TEntity> where TEntity : class, IModel
{
    void Add(TEntity entity);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(int id);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task<bool> ExistsAsync(int id);
    Task<int[]> GetExistingIdsAsync();
}
```

Maak in dezelfde map de klasse `GenericRepository<TEntity>`, die de interface implementeert. De repository moet:

- de `HerstelplaatsContext` ontvangen via constructor injection, in een veld `protected readonly HerstelplaatsContext _context`;
- alle bewerkingen uitvoeren met `_context.Set<TEntity>()` in plaats van een specifieke `DbSet`;
- het achtervoegsel `Async` gebruiken voor elke asynchrone methode;
- `Add`, `Update` en `Delete` **niet** asynchroon maken: ze voegen enkel wijzigingen toe aan de Change Tracker;
- bij `GetByIdAsync` `null` teruggeven als de entiteit niet bestaat.

---

### 3. De specifieke repositories

Maak een interface `IHerstellingRepository` die overerft van `IGenericRepository<Herstelling>`, en een klasse `HerstellingRepository` die overerft van `GenericRepository<Herstelling>` en de interface implementeert. De klasse geeft de context door met `: base(context)`, en schrijft de standaardbewerkingen niet opnieuw.

Neem uit je repository van 06_07 elke methode over die geen standaardbewerking is. Hun parameters, hun returntypes en hun gedrag blijven die uit 05_07 en 06_07:

| Methode | Uit |
|---------|-----|
| `GetByStatusAsync`, `GetSortedByKostprijsAsync`, `GetDuurderDanAsync`, `GetToestellenAsync` | 05_07 |
| `GetOmzetAsync`, `GetGemiddeldeKostprijsAsync`, `GetGemiddeldeKostprijsByStatusAsync`, `GetLaagsteKostprijsAsync`, `GetHoogsteKostprijsAsync` | 05_07 |
| `CountByStatusAsync`, `HasAnyWithStatusAsync` | 05_07 |
| `GetByTechniekerIdAsync`, `GetHerstelOnderdelenAsync`, `GetTotaalPrijsAsync`, `HeeftOnderdelenAsync` | 06_07 |

`TechniekerBestaatAsync` uit 06_07 valt weg: `ExistsAsync` van de generieke repository doet hetzelfde, voor elke tabel.

Maak op dezelfde manier `IOnderdeelRepository` en `OnderdeelRepository`, met één extra methode:

| Methode | Parameters | Geeft terug |
|---------|------------|-------------|
| `WordtGebruiktAsync` | `int onderdeelId` | `Task<bool>` |

`WordtGebruiktAsync` geeft `true` als er minstens één herstelonderdeel naar dat onderdeel verwijst, anders `false`, met `AnyAsync`.

`Technieker` en `HerstelOnderdeel` krijgen geen specifieke repository: de generieke volstaat.

---

### 4. De Unit of Work

Maak in de map Data de interface `IUnitOfWork`:

```csharp
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    // Specifieke repositories omdat deze extra methoden hebben
    IHerstellingRepository HerstellingRepository { get; }
    IOnderdeelRepository OnderdeelRepository { get; }

    // Generieke repositories voor entiteiten die enkel basis-CRUD nodig hebben
    IGenericRepository<Technieker> TechniekerRepository { get; }
    IGenericRepository<HerstelOnderdeel> HerstelOnderdeelRepository { get; }

    // De centrale Save methode (asynchroon)
    Task<int> SaveChangesAsync();
}
```

Maak in dezelfde map de klasse `UnitOfWork`, met lazy loading: een privé veld per repository, en een property die de repository pas aanmaakt als ze de eerste keer nodig is, met `??=`. `SaveChangesAsync` schrijft alle wijzigingen in één keer weg, en geeft het aantal gewijzigde rijen terug.

Registreer in `Program.cs` enkel nog je context en de Unit of Work. De regel voor `IHerstellingRepository` uit 05_07 valt weg:

```csharp
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

---

### 5. De controllers via de Unit of Work

`HerstellingController` en `TechniekerController` krijgen voortaan enkel nog `IUnitOfWork` binnen, en een logger. Geen enkele controller gebruikt nog rechtstreeks je context of een repository.

- Toevoegen, bijwerken en verwijderen gaan via een repository van de Unit of Work, gevolgd door `await _uow.SaveChangesAsync()`.
- Of de technieker bestaat bij een <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> of een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> van een herstelling, vraag je met `_uow.TechniekerRepository.ExistsAsync`.
- De Id van een nieuwe herstelling berekent je API nog altijd zelf: de hoogste Id plus één. Gebruik daarvoor `GetExistingIdsAsync`.
- <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen</code> blijft gesorteerd op klantnaam. `GetAllAsync` belooft geen volgorde: sorteer zelf.

> [!WARNING]
> Krijg je bij een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> een <code style="color:#f03e3e;font-weight:600">500</code>, met in je terminal een melding dat er al een object met hetzelfde Id gevolgd wordt (*already being tracked*)? Dan gaf je Entity Framework Core twee objecten met hetzelfde Id: het object dat je ophaalde om te kijken of het bestaat, en het object uit de body. Werk het object bij dat je ophaalde, of kijk het bestaan na met `ExistsAsync`.

#### Controle

Begin met een database die exact de startgegevens bevat, en doorloop het testscenario van 06_07 opnieuw. Elk antwoord moet hetzelfde zijn.

---

### 6. De onderdelen beheren

Maak een `OnderdeelController` die luistert op <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen</code>, met een `IUnitOfWork` en een logger. Elk endpoint schrijft bij elk verzoek een logbericht van niveau `Information`.

| Methode en route | Gedrag |
| --- | --- |
| <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen</code> | <code style="color:#37b24d;font-weight:600">200 OK</code> met alle onderdelen, op Id gesorteerd |
| <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen/<span style="color:#e64980"><b>{id}</b></span></code> | <code style="color:#37b24d;font-weight:600">200 OK</code> met het onderdeel, of <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body, met een logbericht van niveau `Warning` |
| <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen</code> | <code style="color:#37b24d;font-weight:600">201 Created</code> met het nieuwe onderdeel en zijn adres, of <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body |
| <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen/<span style="color:#e64980"><b>{id}</b></span></code> | <code style="color:#37b24d;font-weight:600">204 No Content</code>, of <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body met een `Warning`, of <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body |
| <span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">onderdelen/<span style="color:#e64980"><b>{id}</b></span></code> | <code style="color:#37b24d;font-weight:600">204 No Content</code>, of <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body met een `Error`, of <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body |

- Bij een <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> negeert je API de Id uit de body: het nieuwe onderdeel krijgt de hoogste Id plus één. Een lege naam, of een prijs die niet groter is dan 0, geeft <code style="color:#f08c00;font-weight:600">400</code>.
- Bij een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> bepaalt het Id uit de URL welk onderdeel je bijwerkt. Je werkt de naam, de beschrijving en de prijs bij, met dezelfde regels als bij een <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span>.
- Bij een <span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> geeft een onderdeel dat nog in een herstelling gebruikt wordt, <code style="color:#f08c00;font-weight:600">400</code>. Vraag het met `WordtGebruiktAsync`. Anders verwijder je het.

Na elke wijziging volgt `await _uow.SaveChangesAsync()`. Bij een <code style="color:#f08c00;font-weight:600">400</code> of een <code style="color:#f08c00;font-weight:600">404</code> verandert er niets, en schrijf je een logbericht van niveau `Warning`, behalve bij een <span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> die niets vindt: dat is `Error`.

> [!IMPORTANT]
> De relatie met `Restrict` uit 06_07 weigert zelf ook een onderdeel dat nog gebruikt wordt. Laat het niet zover komen: dan krijgt de client een <code style="color:#f03e3e;font-weight:600">500</code>. Je API kijkt eerst, en antwoordt netjes.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen/5</code> geeft als resultaat:

```json
{
  "id": 5,
  "naam": "Thermische pasta",
  "beschrijving": null,
  "prijs": 7.50,
  "herstelOnderdelen": null
}
```

---

### 7. Alles samen: een herstelling met haar onderdelen in één keer

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/volledig</code>

De client stuurt een herstelling, met haar onderdelen in `herstelOnderdelen`. Bij dit ene endpoint stuurt de client een navigation property dus wél mee:

```json
{
  "klantNaam": "Hermans",
  "toestel": "Laptop",
  "probleem": "Ventilator en koelpasta vervangen",
  "status": "Ontvangen",
  "kostprijs": 45,
  "techniekerId": 4,
  "herstelOnderdelen": [
    { "onderdeelId": 4, "aantal": 1 },
    { "onderdeelId": 5, "aantal": 0.5 }
  ]
}
```

Het endpoint moet, zoals de schoolopgave met de bestellingen en hun orderlijnen:

1. controleren of de technieker bestaat, met `_uow.TechniekerRepository.ExistsAsync`. Zo niet: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body;
2. controleren of er minstens één onderdeel is. Zo niet: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body;
3. controleren of alle onderdelen bestaan, met één query: `_uow.OnderdeelRepository.GetExistingIdsAsync()`. Ontbreekt er één: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body;
4. controleren of elk aantal groter is dan 0. Zo niet: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> zonder body;
5. de herstelling de hoogste Id plus één geven, en elk herstelonderdeel ook een eigen Id: de hoogste Id plus één, plus twee, enzovoort, met `GetExistingIdsAsync` van de herstelonderdelen;
6. de herstelling toevoegen via de Unit of Work, met haar herstelonderdelen erin;
7. alles in één keer bewaren, met één `await _uow.SaveChangesAsync()`;
8. <code style="color:#37b24d;font-weight:600">201 Created</code> teruggeven met de nieuwe herstelling en haar adres, <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">herstellingen/<span style="color:#e64980"><b>{id}</b></span></code>.

Faalt één controle, dan komt er niets in de database: geen herstelling en geen enkel herstelonderdeel. Elk herstelonderdeel hoort bij de nieuwe herstelling, wat de client ook meestuurt als `herstellingId`. Bij een <code style="color:#f08c00;font-weight:600">400</code> schrijf je een logbericht van niveau `Warning`.

Het antwoord is de herstelling zoals <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/<span style="color:#e64980"><b>{id}</b></span></code> ze toont:

```json
{
  "id": 7,
  "klantNaam": "Hermans",
  "toestel": "Laptop",
  "probleem": "Ventilator en koelpasta vervangen",
  "status": "Ontvangen",
  "kostprijs": 45,
  "techniekerId": 4,
  "technieker": null,
  "herstelOnderdelen": null
}
```

> [!TIP]
> Voeg je de herstelling toe met haar lijst `herstelOnderdelen`, dan voegt Entity Framework Core die herstelonderdelen zelf mee toe, en vult het hun `HerstellingId` in. Je hoeft ze niet apart aan hun repository te geven.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code> over een *object cycle*, terwijl de herstelling wel bewaard is? Dan kent de nieuwe herstelling haar herstelonderdelen, en kennen die haar weer. Denk na over welk object je in je antwoord terugstuurt.

#### Testscenario

Begin met een database die exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal: `7.5` en `7.50` zijn hetzelfde antwoord.

1. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen</code> geeft de onderdelen 1 tot en met 6, in die volgorde. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen/99</code> geeft <code style="color:#f08c00;font-weight:600">404</code> zonder body.
2. Voeg dit onderdeel toe: `{ "id": 50, "naam": "SSD 1 TB", "beschrijving": "NVMe", "prijs": 79.99 }`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met Id 7. De header `Location` eindigt op `/onderdelen/7`; hoofdletters tellen daarbij niet.
3. Voeg een onderdeel toe met een lege naam, en daarna een met prijs `0`. Je krijgt telkens <code style="color:#f08c00;font-weight:600">400</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen</code> geeft nog altijd zeven onderdelen.
4. Werk onderdeel 7 bij met `{ "naam": "SSD 1 TB", "beschrijving": "NVMe Gen4", "prijs": 84.5 }`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> onderdelen/7</code> toont de nieuwe beschrijving en prijs. Werk onderdeel 99 bij: je krijgt <code style="color:#f08c00;font-weight:600">404</code>.
5. Verwijder onderdeel 5. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>: het zit in de herstellingen 1 en 6. Verwijder onderdeel 7. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. Doe het nog eens: nu krijg je <code style="color:#f08c00;font-weight:600">404</code>, en in je terminal staat een `Error`.
6. Registreer de herstelling hierboven, maar met `"techniekerId": 99`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen</code> geeft nog altijd zes herstellingen.
7. Registreer ze met technieker 4, maar met `"onderdeelId": 99` op de tweede lijn. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>. Ook de eerste lijn is niet bewaard: <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/technieker/4</code> geeft `[]`.
8. Registreer ze met `"aantal": 0` op de eerste lijn, en daarna met `"herstelOnderdelen": []`. Je krijgt telkens <code style="color:#f08c00;font-weight:600">400</code>.
9. Registreer de herstelling hierboven, met `"herstellingId": 3` op de eerste lijn. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met herstelling 7 zoals hierboven. De header `Location` eindigt op `/herstellingen/7`.
10. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/7/onderdelen</code> geeft twee herstelonderdelen, met de Id's 8 en 9, allebei bij herstelling 7. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/3/onderdelen</code> geeft nog altijd enkel herstelonderdeel 3.
11. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen/7/prijs</code> geeft `{ "totaalPrijs": 16 }`: 12.25 voor de ventilator, en 3.75 voor een halve tube pasta.
12. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> herstellingen</code> geeft zeven herstellingen, gesorteerd op klantnaam: `Claes`, `Hermans`, `Janssens`, `Maes`, `Peeters`, `Willems`, `Wouters`.
13. Zoek in je controllers naar `HerstelplaatsContext`: je vindt niets meer. `SaveChangesAsync` staat enkel nog in je `UnitOfWork`, en in je controllers als `_uow.SaveChangesAsync()`.
