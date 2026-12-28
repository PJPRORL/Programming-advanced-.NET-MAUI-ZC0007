# 07_03

<b>Hoofdstuk 07</b> &nbsp;·&nbsp; Alles of niets, met één Unit of Work &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je je repositories ombouwen naar een generieke repository met `IModel`, met specifieke repositories erbovenop, achter één Unit of Work, zoals de schoolopgaven van hoofdstuk 7, zonder dat een client iets van die ombouw merkt.

Je leert een bestelling en al haar lijnen in één verzoek ontvangen, alles controleren voor je iets bewaart, en dan alles in één keer bewaren, zoals de schoolopgave met de bestellingen en hun orderlijnen.

Daarnaast merk je dat de generieke repository niet weet welke regels er voor jouw modellen gelden: welke lijnen actief zijn, en welke gegevens een client niet mag veranderen.

## 

## Opdracht

Een klant die aan de balie bestelt, krijgt vandaag eerst een lege bestelling, en daarna komen de lijnen er één voor één bij. Loopt er onderweg iets mis, dan blijft er een halve bestelling achter. De boekhouding wil voortaan een bestelling met al haar lijnen in één keer ontvangen: alles klopt, of er komt niets bij.

Jouw taak is om je repositories om te bouwen naar een generieke repository met specifieke repositories erbovenop, ze achter een Unit of Work te zetten, en een endpoint te maken dat een volledige bestelling in één keer plaatst.

Via de API moet een medewerker, net als in 06_03, bestellijnen en bestellingen kunnen beheren, de fiche opvragen, per bestelling en over alles samen, en lijnen schrappen. Daarnaast moet hij:

1. een bestelling met al haar lijnen in één verzoek kunnen plaatsen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 06_03. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde berichten en dezelfde JSON.

Je modellen en je database veranderen in deze oefening niet. De startgegevens blijven die van 06_03.

---

### 2. IModel

Maak in de map Models de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7 ze geven:

```csharp
public interface IModel
{
    int Id { get; set; }
}
```

Laat elk model ze implementeren: `Bestelling` en `Bestellijn`. Je modellen veranderen daardoor niet: ze hadden al een `Id`. Daarom blijft ook je database dezelfde.

> [!NOTE]
> `IModel` belooft enkel dat een model een `Id` heeft. Zonder die belofte kan de generieke repository in punt 3 niet naar `e.Id` vragen: ze weet niet welk model ze krijgt.

---

### 3. De generieke repository

Maak in de map Repositories de interface `IGenericRepository<TEntity>`. Neem ze letterlijk over, zoals in de schoolopgaven:

```csharp
public interface IGenericRepository<TEntity> where TEntity : class, IModel
{
    // C - Create
    void Add(TEntity entity);

    // R - Read (All)
    Task<IEnumerable<TEntity>> GetAllAsync();

    // R - Read (Single)
    Task<TEntity?> GetByIdAsync(int id);

    // U - Update
    void Update(TEntity entity);

    // D - Delete
    void Delete(TEntity entity);

    // Controleer of een item bestaat
    Task<bool> ExistsAsync(int id);

    // Haal alle bestaande Id's op
    Task<int[]> GetExistingIdsAsync();
}
```

Maak in dezelfde map de klasse `GenericRepository<TEntity>`, die de interface implementeert. Ze:

- krijgt je `BestellijnContext` via haar constructor, en bewaart die in een veld dat `protected readonly` is, zodat een specifieke repository het kan gebruiken;
- werkt in elke methode met `_context.Set<TEntity>()`, niet met een vaste `DbSet`;
- maakt `Add`, `Update` en `Delete` niet asynchroon: ze geven niets terug, en praten niet met de database;
- geeft bij `GetByIdAsync` `null` terug als er niets met die Id is;
- vraagt in `ExistsAsync` enkel of er een rij met die Id is, met `AnyAsync`;
- haalt in `GetExistingIdsAsync` enkel de Id's op, met `Select` en `ToArrayAsync`.

> [!IMPORTANT]
> Toevoegen, bijwerken en verwijderen bewaren niets. Ze vertellen Entity Framework Core enkel wat er moet gebeuren. Na deze oefening roept geen enkele repository nog zelf `SaveChangesAsync` aan.

> [!TIP]
> `Update` zet het object in de context met `Attach`, en zegt dan dat het gewijzigd is, met `EntityState.Modified`. Je leerboek toont de volledige klasse in les 07 van Boek 2.

---

### 4. De specifieke repositories

Een vraag die de generieke repository niet kan beantwoorden, hoort in een specifieke repository. Zoals in de schoolopgaven bestaat die uit twee delen:

- een interface die overerft van `IGenericRepository<Model>`, en enkel de extra methodes declareert;
- een klasse die overerft van `GenericRepository<Model>`, de interface implementeert, en de context doorgeeft met `: base(context)`.

De standaardbewerkingen schrijf je niet opnieuw: die erft de klasse. Een extra methode gebruikt de `_context` van de generieke klasse.

| Interface | Erft van | Extra methodes |
|-----------|----------|----------------|
| `IBestellijnRepository` | `IGenericRepository<Bestellijn>` | `GetActieveAsync`, `GetActiefByIdAsync`, `SchrapAsync`, `HerstelAsync`, `SchrapAllesAsync`, `SchrapAllesVanBestellingAsync`, `GetTotaalActiefAsync`, `GetFicheAsync`, `GetBovenAsync`, `GetGemiddeldeLijnwaardeAsync`, `HasAnyActiefAsync`, `HasAnyActiefInBestellingAsync`, `CountActiefByKlantAsync` |
| `IBestellingRepository` | `IGenericRepository<Bestelling>` | `HeeftLijnenAsync`, `GetFicheAsync` |

`GetActiefByIdAsync` is nieuw: ze geeft de actieve lijn met die Id, of `null`. `GetByIdAsync` van de generieke repository geeft ook een geschrapte lijn, en dat mag je API nergens teruggeven waar ze in 06_03 een <code style="color:#f08c00;font-weight:600">404</code> gaf. `GetAllesAsync` uit 05_03 wordt `GetAllAsync` van de generieke repository.

Wat je repositories in 06_03 nog meer deden, verdwijnt of verandert:

- `CreateAsync`, `UpdateAsync` en `DeleteAsync` worden `Add`, `Update` en `Delete` van de generieke repository, gevolgd door `SaveChangesAsync` van de Unit of Work uit punt 5;
- `GetAllAsync` en `GetByIdAsync` komen van de generieke repository;
- een extra methode die gegevens verandert, zoals `SchrapAsync`, `HerstelAsync` en `SchrapAllesAsync`, blijft, maar bewaart niet meer zelf.

Had je repository in 06_03 nog een extra methode die hier niet staat, dan hoort ze er ook bij. Het gedrag van elke extra methode blijft dat uit 05_03 en 06_03.

> [!WARNING]
> De generieke repository kent je regels niet. Ze geeft geschrapte lijnen even graag terug als actieve, en ze belooft geen volgorde. Kijk voor elk endpoint na of het nog altijd enkel teruggeeft wat het in 06_03 teruggaf, in dezelfde volgorde.

> [!WARNING]
> De waarschuwing over een *object cycle* uit 06_03 blijft gelden.

---

### 5. De Unit of Work

Maak in de map Data de interface `IUnitOfWork`, zoals in de schoolopgaven:

```csharp
public interface IUnitOfWork
{
    IBestellijnRepository BestellijnRepository { get; }
    IBestellingRepository BestellingRepository { get; }

    Task<int> SaveChangesAsync();
}
```

Een repository met extra methodes staat erin met haar specifieke type, de andere met `IGenericRepository<Model>`. Anders kan je controller de extra methodes niet bereiken.

Maak in dezelfde map de klasse `UnitOfWork`. Ze krijgt je `BestellijnContext` via haar constructor, en maakt een repository pas als iemand erom vraagt: met een privé veld per repository en `??=`, zoals in de schoolopgaven:

```csharp
private IBestellijnRepository? _bestellijnRepository;

public IBestellijnRepository BestellijnRepository =>
    _bestellijnRepository ??= new BestellijnRepository(_context);
```

`SaveChangesAsync` roept `SaveChangesAsync` van je context aan, en geeft het aantal gewijzigde rijen terug.

- Program.cs registreert enkel nog je `BestellijnContext` en je Unit of Work, met `AddScoped<IUnitOfWork, UnitOfWork>()`. De regels per repository vallen weg.
- Elke controller krijgt de Unit of Work binnen, en verder enkel zijn logger.

#### Controle

Maak een migratie met de naam `Controle`, zonder iets aan je modellen te veranderen. Ze moet leeg zijn: `Up` en `Down` doen niets. Verwijder ze daarna weer.

Doorloop daarna het testscenario van 06_03 opnieuw. Elk antwoord moet hetzelfde zijn.

---

### 6. Nakijken of iets bestaat

Je API haalde tot nu toe soms een volledig object op, enkel om te weten of het bestaat. Dat hoeft niet meer. Gebruik `ExistsAsync` overal waar je API enkel wil weten óf iets bestaat, en verder niets met het object doet:

- bij <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestellijn</code>: bestaat de bestelling?

`GetExistingIdsAsync` gebruik je in deze oefening nog niet. In hoofdstuk 10 kijk je er een hele lijst Id's mee na in één query.

De berichten en de statuscodes blijven dezelfde.

> [!TIP]
> Kijk in je terminal: `ExistsAsync` stuurt een query met `EXISTS`, zonder de kolommen van het object.

> [!WARNING]
> Moet je het object daarna wijzigen of verwijderen, dan heb je het toch nodig. Haal het dan één keer op met `GetByIdAsync`, en vraag niet eerst `ExistsAsync`: dat zijn twee query's waar één volstaat.

---

### 7. Bijwerken met de generieke repository

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestellijn/<span style="color:#e64980"><b>{id}</b></span></code> werkt zoals vroeger, met dezelfde controles en dezelfde berichten. Het Id staat in de URL. Stuurt de client ook een Id in de body, dan telt enkel dat uit de URL. Daarnaast gelden twee regels, wat de client ook meestuurt:

- bijwerken verandert nooit of een lijn actief is;
- bijwerken verandert nooit bij welke bestelling een lijn hoort.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code>, met in je terminal een melding dat er al een object met hetzelfde Id gevolgd wordt (*already being tracked*), of een melding over een vreemde sleutel? Kijk dan welke objecten je API aan Entity Framework Core geeft, en welke van hun gegevens het als gewijzigd beschouwt.

---

### 8. Alles samen: een bestelling in één keer plaatsen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestelling/volledig</code>

De client stuurt een bestelling, met haar lijnen in `bestellijnen`. Bij dit ene endpoint stuurt de client een navigation property dus wél mee.

```json
{
  "referentie": "BB-2026-004",
  "klantnaam": "Mehdi Aziz",
  "bestellijnen": [
    { "omschrijving": "Processor Ryzen 7 7800X3D", "aantal": 1, "stukPrijs": 389 },
    { "omschrijving": "Koelpasta", "aantal": 2, "stukPrijs": 7.99 }
  ]
}
```

Controleer in deze volgorde, en geef de eerste fout terug die je tegenkomt:

1. de bestelling zelf, met de controles uit 06_03;
2. er zijn geen lijnen: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Een bestelling moet minstens één bestellijn hebben.</code>
3. de lijnen, één voor één, in de volgorde van het verzoek, met de controles op de lijn zelf uit 06_03. De controle of de bestelling bestaat, valt hier weg: de lijnen horen bij de nieuwe bestelling.

Faalt één controle, dan geef je <code style="color:#f08c00;font-weight:600">400 Bad Request</code> terug, en komt er niets in de database: geen bestelling en geen enkele lijn.

Slaagt alles, dan bewaar je de bestelling en al haar lijnen met één `SaveChangesAsync`. Elke nieuwe lijn is actief en hoort bij de nieuwe bestelling, wat de client ook meestuurt. Je geeft <code style="color:#37b24d;font-weight:600">201 Created</code> terug, met het adres van de nieuwe bestelling, en de bestelling zoals <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling/<span style="color:#e64980"><b>{id}</b></span></code> ze ook zou tonen:

```json
{
  "id": 4,
  "referentie": "BB-2026-004",
  "klantnaam": "Mehdi Aziz",
  "bestellijnen": null
}
```

> [!TIP]
> De controles op de lijn zelf bestaan al, voor <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestellijn</code>. Gebruik ze opnieuw, in plaats van ze te kopiëren.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code> over een *object cycle*, terwijl de bestelling wel bewaard is? Dan kent de nieuwe bestelling haar lijnen, en kennen die lijnen haar weer. Denk na over welk object je in je antwoord terugstuurt.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal: `0`, `0.0` en `0.00` zijn hetzelfde antwoord. Rond je sommen af zoals in 04_03.

1. Werk lijn 2 bij. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/2</code> toont aantal 3 en een stukprijs van 104.90, is actief en hoort bij bestelling 1.

   ```json
   { "omschrijving": "DDR5 32 GB kit", "aantal": 3, "stukPrijs": 104.9 }
   ```

2. Werk lijn 5 bij met dezelfde gegevens als in de startgegevens, maar met `bestellingId` `3` en `isActief` `false`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. Lijn 5 is nog altijd actief en hoort nog altijd bij bestelling 2.
3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn</code> geeft de lijnen 1, 2, 3, 5 en 6, in die volgorde. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/4</code> geeft nog altijd <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">We vonden geen actieve bestellijn met Id 4.</code>
4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling/1/fiche</code> geeft `totaalActief` `703.69` en `totaalGeschrapt` `89.95`.
5. Plaats de bestelling uit punt 8, maar met een stukprijs van `0` voor de koelpasta. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">De stukprijs moet groter zijn dan 0.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling</code> geeft nog altijd de bestellingen 1, 2 en 3, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/alles</code> nog altijd zes lijnen.
6. Plaats dezelfde bestelling met een lege klantnaam en zonder lijnen, met `"bestellijnen": []`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een bestelling moet een klantnaam hebben.</code> Zet de klantnaam terug. Nu krijg je <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een bestelling moet minstens één bestellijn hebben.</code>
7. Plaats de bestelling uit punt 8, met `"isActief": false` bij de koelpasta. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met als body de bestelling met Id 4, zoals in punt 8. De header `Location` eindigt op `/api/bestelling/4`; hoofdletters tellen daarbij niet.
8. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/alles</code> geeft acht lijnen. De twee nieuwe lijnen hebben de Id's 7 en 8, zijn allebei actief en horen bij bestelling 4.
9. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling/4/fiche</code> geeft `aantalActieveLijnen` `2`, `aantalGeschrapteLijnen` `0`, `totaalActief` `404.98`, `totaalGeschrapt` `0`, de lijn met de processor als duurste, en `isLeeg` `false`.
10. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestellijn/fiche</code>, over alle lijnen samen, geeft `aantalActieveLijnen` `7`, `aantalGeschrapteLijnen` `1` en `totaalActief` `1272.64`.
11. Verwijder bestelling 4. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Deze bestelling heeft nog bestellijnen.</code>
12. Voeg deze lijn toe: `{ "omschrijving": "Koelpasta", "aantal": 1, "stukPrijs": 7.99, "bestellingId": 99 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen bestelling met Id 99.</code> In je terminal is de controle op de bestelling één query met `EXISTS`.
13. Zoek in je project naar `SaveChangesAsync`. Het staat enkel nog in je `UnitOfWork`, en in je controllers als `_uow.SaveChangesAsync()`. Program.cs registreert enkel nog je context en je Unit of Work.
