# 07_06

<b>Hoofdstuk 07</b> &nbsp;·&nbsp; Alles of niets, met één Unit of Work &nbsp;·&nbsp; Concertzaal &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je je repositories ombouwen naar een generieke repository met `IModel`, met specifieke repositories erbovenop, achter één Unit of Work, zoals de schoolopgaven van hoofdstuk 7, zonder dat een client iets van die ombouw merkt.

Je leert een groep tickets in één verzoek ontvangen, alle concerten van de groep in één query nakijken met `GetExistingIdsAsync`, alles controleren voor je iets bewaart, en dan alles in één keer bewaren, zoals de schoolopgave met de bestellingen en hun orderlijnen.

Daarnaast merk je dat de generieke repository niet weet welke regels er voor jouw modellen gelden: welke tickets geldig zijn, en welke gegevens een client niet mag veranderen.

## 

## Opdracht

Een school belt voor twintig plaatsen naast elkaar. Vandaag verkoopt de medewerker die tickets één voor één. Is er onderweg een plaats al weg, dan is de groep gesplitst: een deel heeft een ticket, de rest niet. De Notenbalk wil voortaan een groep in één keer verkopen: alle plaatsen zijn vrij, of er wordt niets verkocht.

Jouw taak is om je repositories om te bouwen naar een generieke repository met specifieke repositories erbovenop, ze achter een Unit of Work te zetten, en een endpoint te maken dat een groep tickets in één keer verkoopt.

Via de API moet een medewerker, net als in 06_06, tickets en concerten kunnen beheren, tickets verhuizen en herstellen, en de opbrengst opvragen, per concert en over alles samen. Daarnaast moet hij:

1. een groep tickets in één verzoek kunnen verkopen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 06_06. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde berichten en dezelfde JSON.

Je modellen en je database veranderen in deze oefening niet. De startgegevens blijven die van 06_06.

---

### 2. IModel

Maak in de map Models de interface `IModel`, zoals de schoolopgaven van hoofdstuk 7 ze geven:

```csharp
public interface IModel
{
    int Id { get; set; }
}
```

Laat elk model ze implementeren: `Concert` en `Ticket`. Je modellen veranderen daardoor niet: ze hadden al een `Id`. Daarom blijft ook je database dezelfde.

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

- krijgt je `ConcertzaalContext` via haar constructor, en bewaart die in een veld dat `protected readonly` is, zodat een specifieke repository het kan gebruiken;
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
| `ITicketRepository` | `IGenericRepository<Ticket>` | `GetGeldigeAsync`, `GetGeldigByIdAsync`, `AnnuleerAsync`, `HerstelAsync`, `VerhuisAsync`, `IsPlaatsBezetAsync`, `GetOpbrengstAsync`, `GetByRijAsync`, `CountByRijAsync`, `GetGemiddeldePrijsAsync`, `GetSortedByPrijsAsync` |
| `IConcertRepository` | `IGenericRepository<Concert>` | `HeeftTicketsAsync`, `GetTicketsAsync`, `GetOpbrengstAsync` |

`GetGeldigByIdAsync` is nieuw: ze geeft het geldige ticket met die Id, of `null`. `GetByIdAsync` van de generieke repository geeft ook een geannuleerd ticket, en dat mag je API nergens teruggeven waar ze in 06_06 een <code style="color:#f08c00;font-weight:600">404</code> gaf. `GetAllesAsync` uit 05_06 wordt `GetAllAsync` van de generieke repository.

Wat je repositories in 06_06 nog meer deden, verdwijnt of verandert:

- `CreateAsync`, `UpdateAsync` en `DeleteAsync` worden `Add`, `Update` en `Delete` van de generieke repository, gevolgd door `SaveChangesAsync` van de Unit of Work uit punt 5;
- `GetAllAsync` en `GetByIdAsync` komen van de generieke repository;
- een extra methode die gegevens verandert, zoals `AnnuleerAsync`, `HerstelAsync` en `VerhuisAsync`, blijft, maar bewaart niet meer zelf.

Had je repository in 06_06 nog een extra methode die hier niet staat, dan hoort ze er ook bij. Het gedrag van elke extra methode blijft dat uit 05_06 en 06_06.

> [!WARNING]
> De generieke repository kent je regels niet. Ze geeft geannuleerde tickets even graag terug als geldige, en ze belooft geen volgorde. Kijk voor elk endpoint na of het nog altijd enkel teruggeeft wat het in 06_06 teruggaf, in dezelfde volgorde.

> [!WARNING]
> De waarschuwing over een *object cycle* uit 06_06 blijft gelden.

> [!WARNING]
> In 06_06 berekenden je repositories de Id van een nieuw ticket of concert zelf: de hoogste Id plus één. De generieke repository uit les 07 laat de database de Id kiezen, en dat is niet altijd hetzelfde nummer. De teller van PostgreSQL gebruikt een nummer dat vrijkwam niet opnieuw. Hij kent ook de nummers niet die je API in 06_06 zelf koos: dan kan een toevoeging een <code style="color:#f03e3e;font-weight:600">500</code> geven, met *23505* en *duplicate key*. Zorg dat een toevoeging, ook in een groep, nog altijd de hoogste Id plus één krijgt, zoals de schoolopgaven het vragen. Waar je dat doet, kies je zelf.

> [!TIP]
> `GetExistingIdsAsync` geeft je alle Id's van een tabel. Daarmee berekent je controller de hoogste Id plus één, of 1 in een lege tabel, zonder dat je er een specifieke repository voor nodig hebt.

---

### 5. De Unit of Work

Maak in de map Data de interface `IUnitOfWork`, zoals in de schoolopgaven:

```csharp
public interface IUnitOfWork
{
    ITicketRepository TicketRepository { get; }
    IConcertRepository ConcertRepository { get; }

    Task<int> SaveChangesAsync();
}
```

Een repository met extra methodes staat erin met haar specifieke type, de andere met `IGenericRepository<Model>`. Anders kan je controller de extra methodes niet bereiken.

Maak in dezelfde map de klasse `UnitOfWork`. Ze krijgt je `ConcertzaalContext` via haar constructor, en maakt een repository pas als iemand erom vraagt: met een privé veld per repository en `??=`, zoals in de schoolopgaven:

```csharp
private ITicketRepository? _ticketRepository;

public ITicketRepository TicketRepository =>
    _ticketRepository ??= new TicketRepository(_context);
```

`SaveChangesAsync` roept `SaveChangesAsync` van je context aan, en geeft het aantal gewijzigde rijen terug.

- Program.cs registreert enkel nog je `ConcertzaalContext` en je Unit of Work, met `AddScoped<IUnitOfWork, UnitOfWork>()`. De regels per repository vallen weg.
- Elke controller krijgt de Unit of Work binnen, en verder enkel zijn logger.

#### Controle

Maak een migratie met de naam `Controle`, zonder iets aan je modellen te veranderen. Ze moet leeg zijn: `Up` en `Down` doen niets. Verwijder ze daarna weer.

Doorloop daarna het testscenario van 06_06 opnieuw. Elk antwoord moet hetzelfde zijn.

---

### 6. Nakijken of iets bestaat

Je API haalde tot nu toe soms een volledig object op, enkel om te weten of het bestaat. Dat hoeft niet meer. Gebruik `ExistsAsync` overal waar je API enkel wil weten óf iets bestaat, en verder niets met het object doet:

- bij <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets</code>: bestaat het concert?

Bij <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/groep</code> kijk je de concerten van de hele groep na met één query: `GetExistingIdsAsync` van de concertrepository. Daarna kijk je per ticket, in de volgorde van het verzoek, of zijn concert in die lijst staat. De volgorde van de controles en de berichten blijven die van punt 8.

Ook de Id van een nieuw ticket of concert kan je controller berekenen met `GetExistingIdsAsync`, zoals de tip in punt 4 zegt. In een groep krijgt het eerste ticket de hoogste Id plus één, het volgende plus twee, enzovoort.

De berichten en de statuscodes blijven dezelfde.

> [!TIP]
> Kijk in je terminal: `ExistsAsync` stuurt een query met `EXISTS`, zonder de kolommen van het object.

> [!WARNING]
> Moet je het object daarna wijzigen of verwijderen, dan heb je het toch nodig. Haal het dan één keer op met `GetByIdAsync`, en vraag niet eerst `ExistsAsync`: dat zijn twee query's waar één volstaat.

---

### 7. Wijzigen met de generieke repository

<span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/<span style="color:#e64980"><b>{id}</b></span></code> werkt zoals vroeger, met dezelfde controles en dezelfde berichten. Het Id staat in de URL. Stuurt de client ook een Id in de body, dan telt enkel dat uit de URL. Daarnaast gelden twee regels, wat de client ook meestuurt:

- wijzigen verandert nooit of een ticket geannuleerd is;
- wijzigen verandert nooit bij welk concert een ticket hoort.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code>, met in je terminal een melding dat er al een object met hetzelfde Id gevolgd wordt (*already being tracked*), of een melding over een vreemde sleutel? Kijk dan welke objecten je API aan Entity Framework Core geeft, en welke van hun gegevens het als gewijzigd beschouwt.

---

### 8. Alles samen: een groep in één keer verkopen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets/groep</code>

De client stuurt een lijst van tickets, elk met zijn eigen concert.

```json
[
  { "naam": "Jonas Wouters", "rij": 1, "stoel": 5, "prijs": 30, "concertId": 3 },
  { "naam": "Lies Martens", "rij": 1, "stoel": 6, "prijs": 30, "concertId": 3 },
  { "naam": "Ward Peeters", "rij": 3, "stoel": 13, "prijs": 30, "concertId": 1 }
]
```

Controleer in deze volgorde, en geef de eerste fout terug die je tegenkomt:

1. de lijst is leeg: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Een groep moet minstens één ticket bevatten.</code>
2. de tickets, één voor één, in de volgorde van het verzoek, met de controles uit 06_06 voor een nieuw ticket;
3. twee tickets uit de groep op dezelfde plaats van hetzelfde concert: <code style="color:#f08c00;font-weight:600">400 Bad Request</code> met <code style="color:#845ef7">Rij <span style="color:#e64980"><b>{rij}</b></span> stoel <span style="color:#e64980"><b>{stoel}</b></span> komt twee keer voor in deze groep.</code> Komen er meerdere plaatsen dubbel voor, dan noem je de eerste plaats die een tweede keer voorkomt, in de volgorde van het verzoek.

Faalt één controle, dan geef je <code style="color:#f08c00;font-weight:600">400 Bad Request</code> terug, en wordt er niets verkocht: geen enkel ticket uit de groep komt in de database.

Slaagt alles, dan bewaar je alle tickets met één `SaveChangesAsync`. Geen enkel nieuw ticket is geannuleerd, wat de client ook meestuurt. Je geeft <code style="color:#37b24d;font-weight:600">200 OK</code> terug, met de nieuwe tickets, op Id gesorteerd, elk zoals <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> tickets/<span style="color:#e64980"><b>{id}</b></span></code> het zou tonen. Een groep heeft geen eigen adres, en daarom geen <code style="color:#37b24d;font-weight:600">201</code>.

> [!TIP]
> De controles op één ticket bestaan al, voor <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">tickets</code>. Gebruik ze opnieuw, in plaats van ze te kopiëren.

> [!WARNING]
> Krijg je een <code style="color:#f03e3e;font-weight:600">500</code> over een *object cycle*, terwijl de tickets wel bewaard zijn? Dan kent een nieuw ticket zijn concert, en kent dat concert zijn tickets weer. Denk na over hoe je API controleert of een concert bestaat.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks. Bedragen vergelijk je als getal: `0`, `0.0` en `0.00` zijn hetzelfde antwoord.

1. Wijzig ticket 3. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> tickets/3</code> toont de nieuwe naam, is niet geannuleerd en hoort bij concert 1.

   ```json
   { "naam": "Lisa Maes-Peeters", "rij": 3, "stoel": 12, "prijs": 35 }
   ```

2. Wijzig ticket 5 met dezelfde gegevens als in de startgegevens, maar met `concertId` `3` en `isGeannuleerd` `true`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. Ticket 5 hoort nog altijd bij concert 2 en is nog altijd geldig.
3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> tickets</code> geeft de tickets 1, 2, 3, 5 en 6, in die volgorde. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> tickets/4</code> geeft nog altijd <code style="color:#f08c00;font-weight:600">404</code>.
4. Verkoop de groep hierboven, maar met `Lies Martens` op rij 1 stoel 5. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Rij 1 stoel 5 komt twee keer voor in deze groep.</code> De opbrengst van concert 3 is nog altijd `0`.
5. Verkoop de groep hierboven, maar met `concertId` `1` voor `Lies Martens`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Rij 1 stoel 6 is al verkocht.</code> Ook `Jonas Wouters` is niet verkocht: de opbrengst van concert 3 is nog altijd `0`, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> tickets/alles</code> geeft nog altijd zes tickets.
6. Verkoop een lege groep, `[]`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een groep moet minstens één ticket bevatten.</code> Verkoop de groep hierboven met `concertId` `99` voor `Ward Peeters`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">We vonden geen concert met Id 99.</code>
7. Verkoop de groep hierboven, met `"isGeannuleerd": true` bij `Ward Peeters`. Je krijgt <code style="color:#37b24d;font-weight:600">200</code> met drie tickets, met de Id's 7, 8 en 9, en geen van de drie is geannuleerd. Ward zit op de plaats van ticket 4: dat is geannuleerd, en telt dus niet.
8. De opbrengst van concert 3 is `60`, die van concert 1 `155`, en die over alles samen `265`.
9. Herstel ticket 4. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Rij 3 stoel 13 is intussen aan iemand anders verkocht.</code>
10. Kijk in je terminal naar het verzoek met concert 99: de concerten van de groep komen in één query, met enkel hun Id's.
11. Zoek in je project naar `SaveChangesAsync`. Het staat enkel nog in je `UnitOfWork`, en in je controllers als `_uow.SaveChangesAsync()`. Program.cs registreert enkel nog je context en je Unit of Work.
