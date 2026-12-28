# 07_04

<b>Hoofdstuk 07</b> &nbsp;·&nbsp; Eén generieke repository, één Unit of Work &nbsp;·&nbsp; Dierenasiel &nbsp;·&nbsp; niveau <span style="color:#37b24d">●○○</span> &nbsp;·&nbsp; ±2 uur

## Leerdoel

Na deze oefening kan je een generieke repository bouwen met C#-generics en de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7, en ze voor elk model opnieuw gebruiken.

Je leert een specifieke repository laten overerven van de generieke, al je repositories achter één Unit of Work zetten die een repository pas maakt als je erom vraagt, en met `ExistsAsync` nakijken of iets bestaat zonder het op te halen.

Daarnaast merk je dat bijwerken via de generieke repository anders werkt dan je gewoon bent: Entity Framework Core volgt de objecten die je ophaalt, en dat heeft gevolgen.

## 

## Opdracht

De API van Knuffelhof werkt, maar de code herhaalt zich: elke repository haalt op, voegt toe en verwijdert op bijna dezelfde manier. En elke controller vraagt zijn eigen repositories aan.

Jouw taak is om je repositories om te bouwen naar een generieke repository met specifieke repositories erbovenop, ze achter een Unit of Work te zetten, en twee nieuwe endpoints toe te voegen die iets bijwerken.

Via de API moet de website, net als in 06_04, alle dieren en verblijven kunnen opvragen, filteren, zoeken en de fiche tonen, en verblijven kunnen toevoegen en verwijderen. Daarnaast moet ze:

1. de gegevens van een verblijf kunnen bijwerken;
2. een dier naar een ander verblijf kunnen verhuizen, zolang daar plaats is.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 06_04. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde berichten en dezelfde JSON.

Je modellen en je database veranderen in deze oefening niet. De startgegevens blijven die van 06_04.

---

### 2. IModel

Maak in de map Models de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7 ze geven:

```csharp
public interface IModel
{
    int Id { get; set; }
}
```

Laat elk model ze implementeren: `Dier` en `Verblijf`. Je modellen veranderen daardoor niet: ze hadden al een `Id`. Daarom blijft ook je database dezelfde.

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

- krijgt je `AsielContext` via haar constructor, en bewaart die in een veld dat `protected readonly` is, zodat een specifieke repository het kan gebruiken;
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
| `IDierRepository` | `IGenericRepository<Dier>` | `GetBySoortAsync`, `GetJongAsync`, `ZoekAsync`, `GetSoortenAsync`, `GetSortedByLeeftijdAsync`, `CountBySoortAsync`, `HasAnyWithSoortAsync`, `GetGemiddeldeLeeftijdAsync`, `GetGemiddeldeLeeftijdBySoortAsync`, `GetJongsteLeeftijdAsync`, `GetOudsteLeeftijdAsync`, `GetByVerblijfAsync`, `CountByVerblijfAsync`, `HasAnyInVerblijfAsync` |

`Verblijf` krijgt geen eigen repository: de generieke volstaat. De drie methodes uit 06_04 die over de dieren van een verblijf gingen, `GetDierenAsync`, `CountDierenAsync` en `HeeftDierenAsync`, verhuizen naar `IDierRepository`, als `GetByVerblijfAsync`, `CountByVerblijfAsync` en `HasAnyInVerblijfAsync`. Ze geven dieren terug, of tellen ze: ze horen bij de dieren.

Wat je repositories in 06_04 nog meer deden, verdwijnt of verandert:

- `CreateAsync`, `UpdateAsync` en `DeleteAsync` worden `Add`, `Update` en `Delete` van de generieke repository, gevolgd door `SaveChangesAsync` van de Unit of Work uit punt 7;
- `GetAllAsync` en `GetByIdAsync` komen van de generieke repository;
- een extra methode die gegevens verandert, blijft, maar bewaart niet meer zelf. In deze reeks is er geen.

Had je repository in 06_04 nog een extra methode die hier niet staat, dan hoort ze er ook bij. Het gedrag van elke extra methode blijft dat uit 05_04 en 06_04.

> [!WARNING]
> Lijsten blijven op Id gesorteerd. Een database belooft geen volgorde, tenzij je erom vraagt. Kijk na waar je API die volgorde nog vraagt. Of dat in een specifieke repository gebeurt of in je controller, kies je zelf.

> [!WARNING]
> De waarschuwing over een *object cycle* uit 06_04 blijft gelden.

> [!WARNING]
> In 06_04 berekende je repository de Id van een nieuw verblijf zelf: de hoogste Id plus één. De generieke repository uit les 07 laat de database de Id kiezen, en dat is niet altijd hetzelfde nummer. De teller van PostgreSQL gebruikt een nummer dat vrijkwam niet opnieuw. Hij kent ook de nummers niet die je API in 06_04 zelf koos: dan kan een toevoeging een <code style="color:#f03e3e;font-weight:600">500</code> geven, met *23505* en *duplicate key*. Zorg dat een toevoeging nog altijd de hoogste Id plus één krijgt, zoals de schoolopgaven het vragen. Waar je dat doet, kies je zelf.

> [!TIP]
> `GetExistingIdsAsync` geeft je alle Id's van een tabel. Daarmee berekent je controller de hoogste Id plus één, of 1 in een lege tabel, zonder dat je er een specifieke repository voor nodig hebt.

---

### 5. De Unit of Work

Maak in de map Data de interface `IUnitOfWork`, zoals in de schoolopgaven:

```csharp
public interface IUnitOfWork
{
    IDierRepository DierRepository { get; }
    IGenericRepository<Verblijf> VerblijfRepository { get; }

    Task<int> SaveChangesAsync();
}
```

Een repository met extra methodes staat erin met haar specifieke type, de andere met `IGenericRepository<Model>`. Anders kan je controller de extra methodes niet bereiken.

Maak in dezelfde map de klasse `UnitOfWork`. Ze krijgt je `AsielContext` via haar constructor, en maakt een repository pas als iemand erom vraagt: met een privé veld per repository en `??=`, zoals in de schoolopgaven:

```csharp
private IDierRepository? _dierRepository;

public IDierRepository DierRepository =>
    _dierRepository ??= new DierRepository(_context);
```

`SaveChangesAsync` roept `SaveChangesAsync` van je context aan, en geeft het aantal gewijzigde rijen terug.

- Program.cs registreert enkel nog je `AsielContext` en je Unit of Work, met `AddScoped<IUnitOfWork, UnitOfWork>()`. De regels per repository vallen weg.
- Elke controller krijgt de Unit of Work binnen, en verder enkel zijn logger.

#### Controle

Maak een migratie met de naam `Controle`, zonder iets aan je modellen te veranderen. Ze moet leeg zijn: `Up` en `Down` doen niets. Verwijder ze daarna weer.

Doorloop daarna het testscenario van 06_04 opnieuw. Elk antwoord moet hetzelfde zijn.

---

### 6. Nakijken of iets bestaat

Je API haalde tot nu toe soms een volledig object op, enkel om te weten of het bestaat. Dat hoeft niet meer. Gebruik `ExistsAsync` overal waar je API enkel wil weten óf iets bestaat, en verder niets met het object doet:

- overal waar je API nagaat of een verblijf bestaat, voor het de dieren van dat verblijf telt of teruggeeft;
- bij <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">dieren/<span style="color:#e64980"><b>{id}</b></span>/verblijf/<span style="color:#e64980"><b>{verblijfId}</b></span></code> uit punt 8: bestaat het nieuwe verblijf? Voor de capaciteit heb je het verblijf wel nodig: haal het dan meteen op, en sla `ExistsAsync` over.

Voor een nieuw verblijf kan je controller de Id berekenen met `GetExistingIdsAsync`, zoals de tip in punt 4 zegt.

De berichten en de statuscodes blijven dezelfde.

> [!TIP]
> Kijk in je terminal: `ExistsAsync` stuurt een query met `EXISTS`, zonder de kolommen van het object.

> [!WARNING]
> Moet je het object daarna wijzigen of verwijderen, dan heb je het toch nodig. Haal het dan één keer op met `GetByIdAsync`, en vraag niet eerst `ExistsAsync`: dat zijn twee query's waar één volstaat.

---

### 7. Een verblijf bijwerken

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">verblijven/<span style="color:#e64980"><b>{id}</b></span></code>

Het Id staat in de URL, de nieuwe gegevens staan in de body. Stuurt de client ook een Id in de body, dan telt enkel dat uit de URL.

- Het verblijf bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body.
- De naam is leeg: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Een verblijf moet een naam hebben.</code>
- Anders: werk het verblijf bij en geef <code style="color:#37b24d;font-weight:600">204 No Content</code> terug.

Een geweigerde wijziging verandert niets aan het verblijf.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code>, met in je terminal een melding dat er al een object met hetzelfde Id gevolgd wordt (*already being tracked*)? De laptopcontroller uit les 07 loopt hier zelf op vast: neem hem niet zomaar over. Tel hoeveel objecten met hetzelfde Id je API aan Entity Framework Core geeft.

---

### 8. Alles samen: een dier verhuizen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Dieren verhuizen geregeld: naar quarantaine, of naar een rustiger verblijf. Maar in een verblijf kunnen niet meer dieren wonen dan zijn capaciteit toelaat. De generieke repository, de specifieke repositories en de Unit of Work komen samen in één endpoint.

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">dieren/<span style="color:#e64980"><b>{id}</b></span>/verblijf/<span style="color:#e64980"><b>{verblijfId}</b></span></code>

Controleer in deze volgorde:

1. het dier bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body.
2. het verblijf bestaat niet: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">We vonden geen verblijf met Id <span style="color:#e64980"><b>{verblijfId}</b></span>.</code>
3. het dier woont al in dat verblijf: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Dit dier woont al in dit verblijf.</code>
4. er wonen al minstens evenveel dieren in dat verblijf als zijn capaciteit toelaat: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Dit verblijf is vol.</code>

Anders woont het dier voortaan in dat verblijf, en geef je <code style="color:#37b24d;font-weight:600">204 No Content</code> terug. Verder verandert er niets aan het dier.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk verblijf 2 bij. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/2</code> toont de nieuwe naam.

   ```json
   { "naam": "Hondenweide", "capaciteit": 4, "inGebruikSinds": "2012-04-01T00:00:00Z" }
   ```

2. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven</code> geeft de verblijven 1, 2, 3, 4 en 5, in die volgorde.
3. Werk verblijf 99 bij. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>.
4. Werk verblijf 1 bij met een lege naam. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een verblijf moet een naam hebben.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/1</code> toont nog altijd `Kattenkamer`.
5. Werk verblijf 5 bij met de naam `Quarantaine`, een capaciteit van 1 en dezelfde datum als in de startgegevens. Verhuis daarna dier 5 naar verblijf 5. Je krijgt telkens <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/5/dieren</code> geeft enkel dier 5, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/3/dieren</code> geeft `[]`.
6. Verhuis dier 6 naar verblijf 5. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Dit verblijf is vol.</code>
7. Doe stap 5 nog eens. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Dit dier woont al in dit verblijf.</code> Die controle komt vóór de capaciteit.
8. Verhuis dier 5 naar verblijf 99. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen verblijf met Id 99.</code> Verhuis dier 99 naar verblijf 1. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>.
9. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> dieren/5</code> geeft als resultaat:

   ```json
   {
     "id": 5,
     "naam": "Flappie",
     "soort": "konijn",
     "leeftijdInJaren": 2,
     "isGechipt": false,
     "verblijfId": 5,
     "verblijf": null
   }
   ```

10. Verwijder verblijf 3. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>: het is nu leeg.
11. Voeg een verblijf toe met de naam `Opvangkamer`, een capaciteit van 3 en als datum `2026-11-07T00:00:00Z`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, en het nieuwe verblijf heeft Id 6: de hoogste Id is 5.
12. Verhuis dier 1 naar verblijf 99. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen verblijf met Id 99.</code>
13. Zoek in je project naar `SaveChangesAsync`. Het staat enkel nog in je `UnitOfWork`, en in je controllers als `_uow.SaveChangesAsync()`. Program.cs registreert enkel nog je context en je Unit of Work.
