# 07_05

<b>Hoofdstuk 07</b> &nbsp;·&nbsp; Vier repositories, één Unit of Work &nbsp;·&nbsp; Fietsverhuur &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je een API met vier modellen ombouwen naar één generieke repository met `IModel`, specifieke repositories waar je API meer vraagt, en één Unit of Work, zoals de schoolopgaven van hoofdstuk 7.

Je leert per model kiezen tussen de generieke en een specifieke repository, wijzigingen in twee tabellen samen bewaren met één `SaveChangesAsync`, en met `ExistsAsync` nakijken of iets bestaat zonder het op te halen.

Daarnaast merk je dat de generieke repository de regels van je fietsen niet kent.

## 

## Opdracht

Vier modellen, vier repositories, en een controller die er drie tegelijk nodig heeft: de API van Trapdoor groeit. Tegelijk past een verhuring vandaag twee tabellen aan, de fietsen en de verhuringen, in twee aparte stappen. Valt de tweede weg, dan staat er een fiets op verhuurd zonder dat iemand weet waarom.

Jouw taak is om je repositories om te bouwen naar een generieke repository met specifieke repositories erbovenop, ze achter een Unit of Work te zetten, en een accessoire met al zijn koppelingen in één keer te laten verdwijnen.

Via de API moet de balie, net als in 06_05, fietsen kunnen beheren, vervangen, verhuren en terugbrengen, accessoires koppelen en de verhuringen nalezen. Daarnaast moet ze:

1. één koppeling kunnen weghalen;
2. een accessoire uit het assortiment kunnen halen, samen met al zijn koppelingen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 06_05. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde berichten en dezelfde JSON. Ook de verhuringen blijven precies zo werken.

Je modellen en je database veranderen in deze oefening niet. De startgegevens blijven die van 06_05.

---

### 2. IModel

Maak in de map Models de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7 ze geven:

```csharp
public interface IModel
{
    int Id { get; set; }
}
```

Laat elk model ze implementeren: `Fiets`, `Verhuring`, `Accessoire` en `FietsAccessoire`. Je modellen veranderen daardoor niet: ze hadden al een `Id`. Daarom blijft ook je database dezelfde.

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

- krijgt je `FietsverhuurContext` via haar constructor, en bewaart die in een veld dat `protected readonly` is, zodat een specifieke repository het kan gebruiken;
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
| `IFietsRepository` | `IGenericRepository<Fiets>` | `GetBeschikbaarAsync`, `GetTypesAsync`, `GetSortedByPrijsAsync`, `CountBeschikbaarAsync`, `GetGemiddeldePrijsAsync`, `GetLaagstePrijsAsync`, `GetHoogstePrijsAsync`, `SetBeschikbaarAsync` |
| `IVerhuringRepository` | `IGenericRepository<Verhuring>` | `GetHistoriekAsync`, `CountByFietsAsync` |
| `IFietsAccessoireRepository` | `IGenericRepository<FietsAccessoire>` | `GetByFietsIdAsync`, `BestaatKoppelingAsync`, `HeeftKoppelingenAsync`, `VerplaatsAsync`, `GetUitrustingsPrijsAsync` |

`Accessoire` krijgt geen eigen repository: je API vraagt van een accessoire niets meer dan de standaardbewerkingen. `GetHistoriekAsync` is nieuw: ze geeft alle verhuringen, van oud naar nieuw. `GetAllAsync` van de generieke repository belooft geen volgorde.

Wat je repositories in 06_05 nog meer deden, verdwijnt of verandert:

- `CreateAsync`, `UpdateAsync` en `DeleteAsync` worden `Add`, `Update` en `Delete` van de generieke repository, gevolgd door `SaveChangesAsync` van de Unit of Work uit punt 5;
- `GetAllAsync` en `GetByIdAsync` komen van de generieke repository;
- een extra methode die gegevens verandert, zoals `SetBeschikbaarAsync` en `VerplaatsAsync`, blijft, maar bewaart niet meer zelf.

Had je repository in 06_05 nog een extra methode die hier niet staat, dan hoort ze er ook bij. Het gedrag van elke extra methode blijft dat uit 05_05 en 06_05.

> [!WARNING]
> Lijsten blijven gesorteerd zoals vroeger: fietsen, accessoires en koppelingen op Id, de verhuringen van oud naar nieuw. Een database belooft geen volgorde, tenzij je erom vraagt. Kijk na waar je API die volgorde nog vraagt. Of dat in een specifieke repository gebeurt of in je controller, kies je zelf.

> [!WARNING]
> De waarschuwing over een *object cycle* uit 06_05 blijft gelden.

> [!WARNING]
> In 06_05 berekenden je repositories de Id van een nieuwe fiets, verhuring of koppeling zelf: de hoogste Id plus één. De generieke repository uit les 07 laat de database de Id kiezen, en dat is niet altijd hetzelfde nummer. De teller van PostgreSQL gebruikt een nummer dat vrijkwam niet opnieuw. Hij kent ook de nummers niet die je API in 06_05 zelf koos: dan kan een toevoeging een <code style="color:#f03e3e;font-weight:600">500</code> geven, met *23505* en *duplicate key*. Zorg dat een toevoeging nog altijd de hoogste Id plus één krijgt, zoals de schoolopgaven het vragen. Waar je dat doet, kies je zelf.

> [!TIP]
> `GetExistingIdsAsync` geeft je alle Id's van een tabel. Daarmee berekent je controller de hoogste Id plus één, of 1 in een lege tabel, zonder dat je er een specifieke repository voor nodig hebt.

---

### 5. De Unit of Work

Maak in de map Data de interface `IUnitOfWork`, zoals in de schoolopgaven:

```csharp
public interface IUnitOfWork
{
    IFietsRepository FietsRepository { get; }
    IVerhuringRepository VerhuringRepository { get; }
    IGenericRepository<Accessoire> AccessoireRepository { get; }
    IFietsAccessoireRepository FietsAccessoireRepository { get; }

    Task<int> SaveChangesAsync();
}
```

Een repository met extra methodes staat erin met haar specifieke type, de andere met `IGenericRepository<Model>`. Anders kan je controller de extra methodes niet bereiken.

Maak in dezelfde map de klasse `UnitOfWork`. Ze krijgt je `FietsverhuurContext` via haar constructor, en maakt een repository pas als iemand erom vraagt: met een privé veld per repository en `??=`, zoals in de schoolopgaven:

```csharp
private IGenericRepository<Accessoire>? _accessoireRepository;

public IGenericRepository<Accessoire> AccessoireRepository =>
    _accessoireRepository ??= new GenericRepository<Accessoire>(_context);
```

`SaveChangesAsync` roept `SaveChangesAsync` van je context aan, en geeft het aantal gewijzigde rijen terug.

- Program.cs registreert enkel nog je `FietsverhuurContext` en je Unit of Work, met `AddScoped<IUnitOfWork, UnitOfWork>()`. De regels per repository vallen weg.
- Elke controller krijgt de Unit of Work binnen, en verder enkel zijn logger.

#### Controle

Maak een migratie met de naam `Controle`, zonder iets aan je modellen te veranderen. Ze moet leeg zijn: `Up` en `Down` doen niets. Verwijder ze daarna weer.

Doorloop daarna het testscenario van 06_05 opnieuw. Elk antwoord moet hetzelfde zijn.

---

### 6. Nakijken of iets bestaat

Je API haalde tot nu toe soms een volledig object op, enkel om te weten of het bestaat. Dat hoeft niet meer. Gebruik `ExistsAsync` overal waar je API enkel wil weten óf iets bestaat, en verder niets met het object doet:

- bij <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsaccessoires</code>: bestaan de fiets en het accessoire?

Voor een nieuwe fiets, verhuring of koppeling kan je controller de Id berekenen met `GetExistingIdsAsync`, zoals de tip in punt 4 zegt.

De berichten en de statuscodes blijven dezelfde.

> [!TIP]
> Kijk in je terminal: `ExistsAsync` stuurt een query met `EXISTS`, zonder de kolommen van het object.

> [!WARNING]
> Moet je het object daarna wijzigen of verwijderen, dan heb je het toch nodig. Haal het dan één keer op met `GetByIdAsync`, en vraag niet eerst `ExistsAsync`: dat zijn twee query's waar één volstaat.

---

### 7. Eén keer bewaren

Verhuren en terugbrengen passen elk twee tabellen aan: de fietsen en de verhuringen. Die twee wijzigingen gaan voortaan samen naar de database, met één `SaveChangesAsync`.

Bij het bijwerken van een fiets staat het Id in de URL. Stuurt de client ook een Id in de body, dan telt enkel dat uit de URL. En de regel uit 03_05 blijft: bijwerken verandert nooit of een fiets beschikbaar is, wat de client ook meestuurt.

> [!WARNING]
> Krijg je bij het bijwerken van een fiets een <code style="color:#f03e3e;font-weight:600">500</code>, met in je terminal een melding dat er al een object met hetzelfde Id gevolgd wordt (*already being tracked*)? De laptopcontroller uit les 07 loopt hier zelf op vast: neem hem niet zomaar over. Tel hoeveel objecten met hetzelfde Id je API aan Entity Framework Core geeft. Is die fout weg, kijk dan na of een fiets na het bijwerken nog altijd even beschikbaar is als ervoor.

---

### 8. Een koppeling weghalen

<span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsaccessoires/<span style="color:#e64980"><b>{id}</b></span></code>

- De koppeling bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body.
- Anders: verwijder ze en geef <code style="color:#37b24d;font-weight:600">204 No Content</code> terug.

De fiets en het accessoire blijven bestaan, en de verhuringen veranderen niet.

---

### 9. Alles samen: een accessoire uit het assortiment halen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Haalt Trapdoor een accessoire uit het assortiment, dan verdwijnen ook alle koppelingen van dat accessoire. Dat zijn twee soorten wijzigingen in twee tabellen, en ze horen bij elkaar: of alles verdwijnt, of niets. Eén ding kan niet: een accessoire weghalen dat nu met een fiets op pad is.

<span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">accessoires/<span style="color:#e64980"><b>{id}</b></span></code>

Controleer in deze volgorde:

1. het accessoire bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> zonder body.
2. het accessoire hoort bij een fiets die verhuurd is: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Dit accessoire hoort bij een verhuurde fiets.</code>

Anders verwijder je het accessoire en al zijn koppelingen, met één `SaveChangesAsync`, en geef je <code style="color:#37b24d;font-weight:600">204 No Content</code> terug. De fietsen blijven bestaan, en de verhuringen veranderen niet.

> [!IMPORTANT]
> De regel uit 06_05 blijft: een accessoire waarnaar nog een koppeling verwijst, mag de database niet laten verwijderen. Pas je relatie dus niet aan. Je API ruimt zelf op.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code> over een relatie die verbroken wordt (*severed*), of over een vreemde sleutel? Dan verwijst er bij het bewaren nog een koppeling naar het accessoire.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk fiets 2 bij. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsen/2</code> toont framemaat 50 en een prijs per dag van 19.00, en de fiets is nog altijd beschikbaar.

   ```json
   { "type": "mountainbike", "framemaat": 50, "prijsPerDag": 19 }
   ```

2. Werk fiets 3 bij met type `e-bike`, framemaat 56, een prijs per dag van 27.00 en `isBeschikbaar` `true`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. De fiets is nog altijd niet beschikbaar.
3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsen</code> geeft de fietsen 1, 2, 3 en 4, in die volgorde. Werk fiets 99 bij. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>.
4. Haal koppeling 6 weg. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. Doe het nog eens: nu krijg je <code style="color:#f08c00;font-weight:600">404</code>.
5. Koppel accessoire 2 aan fiets 3, met aantal 1. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, en de nieuwe koppeling heeft Id 6: de hoogste Id is 5, want koppeling 6 haalde je net weg.
6. Haal accessoire 2 uit het assortiment. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Dit accessoire hoort bij een verhuurde fiets.</code> Koppeling 4 en 6 bestaan nog.
7. Breng fiets 3 terug. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. De verhuringen bevatten één regel: `teruggebracht`.
8. Haal accessoire 2 uit het assortiment. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsaccessoires/4</code> en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsaccessoires/6</code> geven <code style="color:#f08c00;font-weight:600">404</code>, <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> accessoires</code> geeft de accessoires 1, 3 en 4.
9. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsen/2/accessoires</code> geeft enkel koppeling 3. De verhuringen bevatten nog altijd één regel.
10. Probeer in pgAdmin of in VS Code accessoire 1 rechtstreeks uit de tabel te verwijderen. De database weigert, met een melding over de vreemde sleutel.
11. Haal accessoire 99 uit het assortiment. Je krijgt <code style="color:#f08c00;font-weight:600">404</code>.
12. Leg een koppeling met `{ "fietsId": 99, "accessoireId": 1, "aantal": 1 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen fiets met Id 99.</code> In je terminal is de controle op de fiets één query met `EXISTS`.
13. Zoek in je project naar `SaveChangesAsync`. Het staat enkel nog in je `UnitOfWork`, en in je controllers als `_uow.SaveChangesAsync()`. Program.cs registreert enkel nog je context en je Unit of Work.
