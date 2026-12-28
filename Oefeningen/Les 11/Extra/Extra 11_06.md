# 11_06

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Een service met een mock, en ModelState in een test &nbsp;·&nbsp; Concertzaal &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je een service testen die haar gegevens uit een repository haalt, zoals de schoolopgave met de inschrijvingen en haar beperkte capaciteit: je mock geeft per test het antwoord dat je nodig hebt, en `Verify` kijkt na hoe vaak de service het vroeg, en met welke waarde.

Je leert een fout in `ModelState` zelf klaarzetten in je Arrange. Een unit test kijkt geen Data Annotations na, dus zo test je de volgorde uit 10_06: eerst <code style="color:#f08c00;font-weight:600">404</code>, dan <code style="color:#f08c00;font-weight:600">400</code>.

Daarnaast test je de regel uit 10_06 die het eigen ticket overslaat, en merk je dat ongeldige invoer de repository niet eens mag bereiken.

## 

## Opdracht

De zaal telt 20 rijen van 30 stoelen. Wie een groep wil boeken, wil vooraf weten of er nog genoeg plaats is. Die regel komt in een service. En de regels uit 10_06 mogen nooit meer stilletjes veranderen.

Jouw taak is om een service te maken die beoordeelt of er nog plaats is, ze via een endpoint beschikbaar te maken, en de service en je controller voor de tickets te testen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_06. Alle endpoints blijven antwoorden zoals in 10_06. Er komen een methode in je repository, een service en een endpoint bij.

Voeg een NUnit-testproject toe, voor .NET 10, met een verwijzing naar je API en met Moq, zoals in 11_04.

---

### 2. Een vraag aan de database

Voeg aan de repository van de concerten deze methode toe:

```csharp
Task<int> AantalVerkochteTicketsAsync(int concertId)
```

Ze geeft het aantal tickets van dat concert dat niet geannuleerd is.

---

### 3. De service

Maak in je API een map `Services`, met een interface `IPlaatsService` en een klasse `PlaatsService`. De service krijgt via haar constructor je Unit of Work. Maak ook een klasse `PlaatsResultaat` met `bool Goedgekeurd`, `int AantalToegekend` en `int ResterendNa`.

```csharp
Task<PlaatsResultaat> BeoordeelAsync(int concertId, int zaalcapaciteit, int aantalGevraagd)
```

De regels:

- `concertId`, `zaalcapaciteit` en `aantalGevraagd` moeten positief zijn. Anders gooit de service een `ArgumentOutOfRangeException`, en vraagt ze niets aan de repository.
- Anders vraagt de service het aantal verkochte tickets op, precies één keer, met het `concertId`.
- Is dat aantal negatief of groter dan de zaalcapaciteit, dan gooit de service een `InvalidOperationException`.
- Past de vraag in wat er nog vrij is, dan is ze goedgekeurd: `AantalToegekend` is het gevraagde aantal, en `ResterendNa` wat er daarna nog vrij is.
- Past ze niet, dan is ze afgewezen: `AantalToegekend` is `0`, en `ResterendNa` is wat er nu vrij is.

Registreer de service in Program.cs met `AddScoped`.

---

### 4. Het endpoint

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">concerten/<span style="color:#e64980"><b>{id}</b></span>/plaatsen/<span style="color:#e64980"><b>{aantal}</b></span></code> geeft <code style="color:#37b24d;font-weight:600">200</code> met het resultaat van de service, voor een zaal van 600 plaatsen. Bestaat het concert niet, dan geeft je API <code style="color:#f08c00;font-weight:600">404</code>, zonder body. Een aantal van 0 of minder geeft <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Vraag minstens één plaats.</code>, als één zin.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> concerten/2/plaatsen/4</code> geeft, met de startgegevens:

```json
{ "goedgekeurd": true, "aantalToegekend": 4, "resterendNa": 594 }
```

---

### 5. De tests

Voor `PlaatsService`, met een verse mock in `[SetUp]`, en per test het aantal verkochte tickets dat je mock teruggeeft:

| Verkocht | Capaciteit | Gevraagd | Verwacht |
| ---: | ---: | ---: | --- |
| 0 | 600 | 2 | goedgekeurd; 2 toegekend; 598 resterend |
| 595 | 600 | 5 | goedgekeurd; 5 toegekend; 0 resterend |
| 598 | 600 | 3 | afgewezen; 0 toegekend; 2 resterend |
| 600 | 600 | 1 | afgewezen; 0 toegekend; 0 resterend |

Test daarnaast:

- een gevraagd aantal van `0` geeft een `ArgumentOutOfRangeException`, en de repository werd nooit opgeroepen;
- een repository die `601` teruggeeft, geeft een `InvalidOperationException`;
- voor een geldige vraag werd de repository precies één keer opgeroepen, met concert `2`.

Voor de controller van de tickets, met `PUT tickets/{id}`:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een ticket dat niet bestaat, met een foute body | de repository geeft `null`; `ModelState` heeft een fout bij `Naam` | `NotFoundResult`; `SaveChangesAsync` nooit |
| een ticket dat bestaat, met een foute body | de repository geeft ticket 7; `ModelState` heeft een fout bij `Naam` | een `ValidationProblemDetails` met de sleutel `Naam`; `SaveChangesAsync` nooit |
| ticket 7 op zijn eigen stoel | ticket 7 zit op rij 1 stoel 5 van concert 2; de body houdt die stoel | `NoContentResult`; `SaveChangesAsync` precies één keer |
| ticket 7 naar een stoel van een ander ticket | rij 1 stoel 7 van concert 2 is van ticket 8 | een `ValidationProblemDetails` met de sleutel `Stoel`; `SaveChangesAsync` nooit |

Gebruik de namen van je eigen repositories en methodes: wat je eigen controle uit 10_06 oproept om een verkochte stoel te vinden, zet je in de `Setup`.

> [!IMPORTANT]
> Een unit test roept je methode rechtstreeks op. Er loopt geen Data Annotation, dus `ModelState` blijft leeg, wat er ook in je write-DTO staat. Zet de fout zelf klaar in je Arrange, met `ModelState.AddModelError()` op de controller.

> [!TIP]
> Een uitzondering test je met `Assert.That(() => …, Throws.TypeOf<…>())`, zoals in les 11 van Boek 2. Bij een `async` methode schrijf je de lambda als `async () => await …`.

---

### 6. Alles samen: de regels vastleggen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

De regel over de plaatsen, de regel over de eigen stoel en de volgorde van <code style="color:#f08c00;font-weight:600">404</code> en <code style="color:#f08c00;font-weight:600">400</code> liggen nu vast in tests. Je draait alles, en breekt daarna telkens één regel.

#### Testscenario

1. Klik in de Test Explorer op *Run All*. Je ziet elf tests, allemaal groen: zeven voor de service en vier voor de controller.
2. Start je API. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> concerten/2/plaatsen/4</code> geeft de JSON uit punt 4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> concerten/99/plaatsen/4</code> geeft <code style="color:#f08c00;font-weight:600">404</code>, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> concerten/2/plaatsen/0</code> geeft <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Vraag minstens één plaats.</code>
3. Laat de service bij een afgewezen vraag altijd `ResterendNa` `0` geven. Enkel de test met 598 verkochte tickets wordt rood: bij 600 verkochte tickets is `0` toevallig juist. Zet het terug.
4. Laat de service de repository oproepen vóór de controle op het gevraagde aantal. De test met `0` wordt rood: `Verify` met `Times.Never` merkt het. Zet het terug.
5. Haal in je controle uit 10_06 de uitzondering voor het eigen ticket weg. Enkel de test met ticket 7 op zijn eigen stoel wordt rood. Zet ze terug.
6. Zet in je PUT de controle op `ModelState` vóór de controle of het ticket bestaat. Enkel de test met het ticket dat niet bestaat wordt rood. Zet het terug.
7. Draai alles nog één keer. Elf tests, allemaal groen.
