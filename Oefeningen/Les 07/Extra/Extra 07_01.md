# 07_01

<b>Hoofdstuk 07</b> &nbsp;·&nbsp; Eén generieke repository, één Unit of Work &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#37b24d">●○○</span> &nbsp;·&nbsp; ±2 uur

## Leerdoel

Na deze oefening kan je een generieke repository bouwen met C#-generics en de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7, en ze voor elk model opnieuw gebruiken.

Je leert een specifieke repository laten overerven van de generieke, al je repositories achter één Unit of Work zetten die een repository pas maakt als je erom vraagt, en met `ExistsAsync` nakijken of iets bestaat zonder het op te halen.

Daarnaast merk je dat bijwerken via de generieke repository anders werkt dan je gewoon bent: Entity Framework Core volgt de objecten die je ophaalt, en dat heeft gevolgen.

## 

## Opdracht

De API van Bit & Byte werkt, maar de code herhaalt zich: elke repository haalt op, voegt toe en verwijdert op bijna dezelfde manier. En elke controller vraagt zijn eigen repositories aan.

Jouw taak is om je repositories om te bouwen naar een generieke repository met specifieke repositories erbovenop, ze achter een Unit of Work te zetten, en twee nieuwe endpoints toe te voegen die iets bijwerken.

Via de API moet de website, net als in 06_01, alle artikelen en leveranciers kunnen opvragen, filteren en de fiche tonen, en leveranciers kunnen toevoegen en verwijderen. Daarnaast moet ze:

1. de gegevens van een leverancier kunnen bijwerken;
2. een artikel bij een andere leverancier kunnen onderbrengen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 06_01. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde berichten en dezelfde JSON.

Je modellen en je database veranderen in deze oefening niet. De startgegevens blijven die van 06_01.

---

### 2. IModel

Maak in de map Models de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7 ze geven:

```csharp
public interface IModel
{
    int Id { get; set; }
}
```

Laat elk model ze implementeren: `Artikel` en `Leverancier`. Je modellen veranderen daardoor niet: ze hadden al een `Id`. Daarom blijft ook je database dezelfde.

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

- krijgt je `ArtikelContext` via haar constructor, en bewaart die in een veld dat `protected readonly` is, zodat een specifieke repository het kan gebruiken;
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
| `IArtikelRepository` | `IGenericRepository<Artikel>` | `GetBySoortAsync`, `GetVoorradigAsync`, `GetByMerkAsync`, `GetMerkenAsync`, `GetSortedByPrijsAsync`, `CountBySoortAsync`, `HasAnyVanMerkAsync`, `GetByLeverancierAsync`, `CountByLeverancierAsync`, `HasAnyVanLeverancierAsync` |

`Leverancier` krijgt geen eigen repository: de generieke volstaat. De drie methodes uit 06_01 die over de artikelen van een leverancier gingen, `GetArtikelenAsync`, `CountArtikelenAsync` en `HeeftArtikelenAsync`, verhuizen naar `IArtikelRepository`, als `GetByLeverancierAsync`, `CountByLeverancierAsync` en `HasAnyVanLeverancierAsync`. Ze geven artikelen terug, of tellen ze: ze horen bij de artikelen.

Wat je repositories in 06_01 nog meer deden, verdwijnt of verandert:

- `CreateAsync`, `UpdateAsync` en `DeleteAsync` worden `Add`, `Update` en `Delete` van de generieke repository, gevolgd door `SaveChangesAsync` van de Unit of Work uit punt 7;
- `GetAllAsync` en `GetByIdAsync` komen van de generieke repository;
- een extra methode die gegevens verandert, blijft, maar bewaart niet meer zelf. In deze reeks is er geen.

Had je repository in 06_01 nog een extra methode die hier niet staat, dan hoort ze er ook bij. Het gedrag van elke extra methode blijft dat uit 05_01 en 06_01.

> [!WARNING]
> Lijsten blijven op Id gesorteerd. Een database belooft geen volgorde, tenzij je erom vraagt. Kijk na waar je API die volgorde nog vraagt. Of dat in een specifieke repository gebeurt of in je controller, kies je zelf.

> [!WARNING]
> De waarschuwing over een *object cycle* uit 06_01 blijft gelden.

---

### 5. De Unit of Work

Maak in de map Data de interface `IUnitOfWork`, zoals in de schoolopgaven:

```csharp
public interface IUnitOfWork
{
    IArtikelRepository ArtikelRepository { get; }
    IGenericRepository<Leverancier> LeverancierRepository { get; }

    Task<int> SaveChangesAsync();
}
```

Een repository met extra methodes staat erin met haar specifieke type, de andere met `IGenericRepository<Model>`. Anders kan je controller de extra methodes niet bereiken.

Maak in dezelfde map de klasse `UnitOfWork`. Ze krijgt je `ArtikelContext` via haar constructor, en maakt een repository pas als iemand erom vraagt: met een privé veld per repository en `??=`, zoals in de schoolopgaven:

```csharp
private IArtikelRepository? _artikelRepository;

public IArtikelRepository ArtikelRepository =>
    _artikelRepository ??= new ArtikelRepository(_context);
```

`SaveChangesAsync` roept `SaveChangesAsync` van je context aan, en geeft het aantal gewijzigde rijen terug.

- Program.cs registreert enkel nog je `ArtikelContext` en je Unit of Work, met `AddScoped<IUnitOfWork, UnitOfWork>()`. De regels per repository vallen weg.
- Elke controller krijgt de Unit of Work binnen, en verder enkel zijn logger.

#### Controle

Maak een migratie met de naam `Controle`, zonder iets aan je modellen te veranderen. Ze moet leeg zijn: `Up` en `Down` doen niets. Verwijder ze daarna weer.

Doorloop daarna het testscenario van 06_01 opnieuw. Elk antwoord moet hetzelfde zijn.

---

### 6. Nakijken of iets bestaat

Je API haalde tot nu toe soms een volledig object op, enkel om te weten of het bestaat. Dat hoeft niet meer. Gebruik `ExistsAsync` overal waar je API enkel wil weten óf iets bestaat, en verder niets met het object doet:

- bij <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/leverancier/<span style="color:#e64980"><b>{id}</b></span>/artikelen</code> en <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/leverancier/<span style="color:#e64980"><b>{id}</b></span>/artikelen/tellen</code>: bestaat de leverancier?
- bij <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel/<span style="color:#e64980"><b>{id}</b></span>/leverancier/<span style="color:#e64980"><b>{leverancierId}</b></span></code> uit punt 8: bestaat de nieuwe leverancier?

`GetExistingIdsAsync` gebruik je in deze oefening nog niet. In hoofdstuk 10 kijk je er een hele lijst Id's mee na in één query.

De berichten en de statuscodes blijven dezelfde.

> [!TIP]
> Kijk in je terminal: `ExistsAsync` stuurt een query met `EXISTS`, zonder de kolommen van het object.

> [!WARNING]
> Moet je het object daarna wijzigen of verwijderen, dan heb je het toch nodig. Haal het dan één keer op met `GetByIdAsync`, en vraag niet eerst `ExistsAsync`: dat zijn twee query's waar één volstaat.

---

### 7. Een leverancier bijwerken

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/leverancier/<span style="color:#e64980"><b>{id}</b></span></code>

Het Id staat in de URL, de nieuwe gegevens staan in de body. Stuurt de client ook een Id in de body, dan telt enkel dat uit de URL.

- De leverancier bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> met <code style="color:#845ef7">Kan geen leverancier bijwerken met Id <span style="color:#e64980"><b>{id}</b></span>, omdat deze niet bestaat.</code>
- De naam is leeg: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Een leverancier moet een naam hebben.</code>
- Anders: werk de leverancier bij en geef <code style="color:#37b24d;font-weight:600">204 No Content</code> terug.

Een geweigerde wijziging verandert niets aan de leverancier.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code>, met in je terminal een melding dat er al een object met hetzelfde Id gevolgd wordt (*already being tracked*)? De laptopcontroller uit les 07 loopt hier zelf op vast: neem hem niet zomaar over. Tel hoeveel objecten met hetzelfde Id je API aan Entity Framework Core geeft.

---

### 8. Alles samen: een artikel naar een andere leverancier

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Soms neemt een andere leverancier een artikel over. De generieke repository, de specifieke repositories en de Unit of Work komen samen in één endpoint.

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/artikel/<span style="color:#e64980"><b>{id}</b></span>/leverancier/<span style="color:#e64980"><b>{leverancierId}</b></span></code>

Controleer in deze volgorde:

1. het artikel bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> met <code style="color:#845ef7">We vonden geen artikel met Id <span style="color:#e64980"><b>{id}</b></span>.</code>
2. de leverancier bestaat niet: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">We vonden geen leverancier met Id <span style="color:#e64980"><b>{leverancierId}</b></span>.</code>
3. het artikel komt al van die leverancier: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Dit artikel komt al van deze leverancier.</code>

Anders hoort het artikel voortaan bij die leverancier, en geef je <code style="color:#37b24d;font-weight:600">204 No Content</code> terug. Verder verandert er niets aan het artikel.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk leverancier 2 bij. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/2</code> toont de nieuwe naam.

   ```json
   { "naam": "Componentenhuis NL", "land": "Nederland", "partnerSinds": "2019-06-15T00:00:00Z" }
   ```

2. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier</code> geeft de leveranciers 1, 2, 3 en 4, in die volgorde.
3. Werk leverancier 99 bij. Je krijgt <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">Kan geen leverancier bijwerken met Id 99, omdat deze niet bestaat.</code>
4. Werk leverancier 1 bij met een lege naam. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een leverancier moet een naam hebben.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/1</code> toont nog altijd `TechDistri`.
5. Breng artikel 4 onder bij leverancier 4. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/4/artikelen</code> geeft enkel artikel 4, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/leverancier/3/artikelen</code> enkel artikel 3.
6. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/artikel/4</code> geeft dezelfde JSON als in 06_01, maar met `leverancierId` `4`.
7. Doe stap 5 nog eens. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Dit artikel komt al van deze leverancier.</code>
8. Breng artikel 4 onder bij leverancier 99. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen leverancier met Id 99.</code> Breng artikel 99 onder bij leverancier 1. Je krijgt <code style="color:#f08c00;font-weight:600">404</code> met <code style="color:#845ef7">We vonden geen artikel met Id 99.</code>
9. Verwijder leverancier 4. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Deze leverancier levert nog artikelen.</code>
10. Breng artikel 4 terug onder bij leverancier 3, en verwijder leverancier 4. Je krijgt telkens <code style="color:#37b24d;font-weight:600">204</code>.
11. Voeg een leverancier toe met de naam `Kabelkoning`, als land `België` en partner sinds `2026-11-07T00:00:00Z`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, en de nieuwe leverancier heeft Id 5.
12. Breng artikel 1 onder bij leverancier 99. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen leverancier met Id 99.</code> In je terminal is de controle op de leverancier één query met `EXISTS`, zonder de kolommen van een leverancier.
13. Zoek in je project naar `SaveChangesAsync`. Het staat enkel nog in je `UnitOfWork`, en in je controllers als `_uow.SaveChangesAsync()`. Program.cs registreert enkel nog je context en je Unit of Work.
