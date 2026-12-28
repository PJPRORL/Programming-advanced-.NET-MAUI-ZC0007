# 11_03

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Een service met een mock, en ModelState in een test &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#f03e3e">●●●</span> &nbsp;·&nbsp; ±3 uur

## Leerdoel

Na deze oefening kan je een service testen die haar gegevens uit een repository haalt, zoals de schoolopgave met de inschrijvingen: je mock geeft per test het antwoord dat je nodig hebt, en `Verify` kijkt na hoe vaak de service het vroeg, en met welke waarde.

Je leert een fout in `ModelState` zelf klaarzetten in je Arrange. Een unit test kijkt geen Data Annotations na, dus zo test je de volgorde uit 10_03: eerst <code style="color:#f08c00;font-weight:600">404</code>, dan <code style="color:#f08c00;font-weight:600">400</code>.

Daarnaast merk je dat een uitzondering ook een uitkomst is: ongeldige invoer mag de repository niet eens bereiken.

## 

## Opdracht

De boekhouding geeft vaste klanten korting, en extra korting op grote bestellingen. Die regel komt in een service, zodat elke controller ze kan gebruiken. En de volgorde van <code style="color:#f08c00;font-weight:600">404</code> en <code style="color:#f08c00;font-weight:600">400</code> uit 10_03 mag nooit meer stilletjes veranderen.

Jouw taak is om een service te maken die de korting van een klant berekent, ze via een endpoint beschikbaar te maken, en de service en je controller voor de bestellijnen te testen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_03. Alle endpoints blijven antwoorden zoals in 10_03. Er komen een methode in je repository, een service en een endpoint bij.

Voeg een NUnit-testproject toe, voor .NET 10, met een verwijzing naar je API en met Moq, zoals in 11_01.

---

### 2. Een vraag aan de database

Voeg aan de repository van de bestellingen deze methode toe:

```csharp
Task<int> AantalBestellingenVanKlantAsync(string klantnaam)
```

Ze geeft het aantal bestellingen van die klant. Hoofdletters tellen niet mee, zoals in het klantenoverzicht van 09_03.

---

### 3. De service

Maak in je API een map `Services`, met een interface `IKlantkortingService` en een klasse `KlantkortingService`. De service krijgt via haar constructor je Unit of Work. Maak ook een klasse `KortingResultaat` met `int Kortingspercentage`, `decimal Korting` en `decimal TeBetalen`.

```csharp
Task<KortingResultaat> BerekenAsync(string klantnaam, decimal bedrag)
```

De regels:

- Een lege klantnaam, of een naam met enkel spaties, geeft een `ArgumentException`. Een negatief bedrag geeft een `ArgumentOutOfRangeException`. In beide gevallen vraagt de service niets aan de repository.
- Anders vraagt de service het aantal bestellingen van de klant op, precies één keer.
- Geeft de repository een negatief aantal, dan gooit de service een `InvalidOperationException`.
- Een klant met 3 of meer bestellingen krijgt 5%. Een bedrag van 1000 of meer krijgt 2%. Allebei samen geeft 7%.
- De korting is het bedrag maal het percentage, en nooit meer dan € 100,00. `TeBetalen` is het bedrag min de korting. Er wordt niet afgerond.

Registreer de service in Program.cs met `AddScoped`.

---

### 4. Het endpoint

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/bestelling/klant/<span style="color:#e64980"><b>{klantnaam}</b></span>/korting/<span style="color:#e64980"><b>{bedrag}</b></span></code> geeft <code style="color:#37b24d;font-weight:600">200</code> met het resultaat van de service. Een negatief bedrag geeft <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een bedrag kan niet negatief zijn.</code>, als één zin: je controller kijkt dat na voor hij de service oproept.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling/klant/An Vermeulen/korting/1200</code> geeft, met de startgegevens:

```json
{ "kortingspercentage": 2, "korting": 24, "teBetalen": 1176 }
```

---

### 5. De tests

Voor `KlantkortingService`, met een verse mock in `[SetUp]`, en per test het aantal bestellingen dat je mock teruggeeft:

| Bestellingen | Bedrag | Percentage | Korting | Te betalen |
| ---: | ---: | ---: | ---: | ---: |
| 0 | 200.00 | 0 | 0.00 | 200.00 |
| 3 | 200.00 | 5 | 10.00 | 190.00 |
| 1 | 1200.00 | 2 | 24.00 | 1176.00 |
| 5 | 2000.00 | 7 | 100.00 | 1900.00 |
| 3 | 0.00 | 5 | 0.00 | 0.00 |

Test daarnaast:

- een negatief bedrag geeft een `ArgumentOutOfRangeException`, en de repository werd nooit opgeroepen;
- een lege klantnaam geeft een `ArgumentException`, en de repository werd nooit opgeroepen;
- een repository die `-1` teruggeeft, geeft een `InvalidOperationException`;
- voor een geldige vraag werd de repository precies één keer opgeroepen, met `An Vermeulen`.

Voor de controller van de bestellijnen, met `PUT api/bestellijn/{id}`:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een lijn die niet bestaat, met een foute body | de repository geeft `null`; `ModelState` heeft een fout bij `StukPrijs` | `NotFoundObjectResult`, met <code style="color:#845ef7">We vonden geen actieve bestellijn met Id 99.</code>; `SaveChangesAsync` nooit |
| een lijn die bestaat, met een foute body | de repository geeft lijn 7; `ModelState` heeft een fout bij `StukPrijs` | een `ValidationProblemDetails` met de sleutel `StukPrijs`; `SaveChangesAsync` nooit |
| een lijn die bestaat, met een geldige body | de repository geeft lijn 7, actief, bij bestelling 3 | `NoContentResult`; lijn 7 heeft het nieuwe aantal, is nog altijd actief, en hoort nog altijd bij bestelling 3 |

> [!IMPORTANT]
> Een unit test roept je methode rechtstreeks op. Er loopt geen Data Annotation, dus `ModelState` blijft leeg, wat er ook in je write-DTO staat. Zet de fout zelf klaar in je Arrange, met `ModelState.AddModelError()` op de controller, zoals ASP.NET Core het in een echt verzoek zou doen.

> [!TIP]
> Een uitzondering test je met `Assert.That(() => …, Throws.TypeOf<…>())`, zoals in de tabel met de voorwaarden van `Assert.That` in les 11 van Boek 2. Bij een `async` methode schrijf je de lambda als `async () => await …`.

---

### 6. Alles samen: de regels vastleggen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

De regels voor de korting en de volgorde van <code style="color:#f08c00;font-weight:600">404</code> en <code style="color:#f08c00;font-weight:600">400</code> liggen nu vast in tests. Je draait alles, en breekt daarna telkens één regel.

#### Testscenario

1. Klik in de Test Explorer op *Run All*. Je ziet twaalf tests, allemaal groen: negen voor de service en drie voor de controller.
2. Start je API. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling/klant/An Vermeulen/korting/1200</code> geeft de JSON uit punt 4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/bestelling/klant/an vermeulen/korting/-5</code> geeft <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Een bedrag kan niet negatief zijn.</code>
3. Haal in de service de grens van € 100,00 weg. Enkel de test met 5 bestellingen en 2000 euro wordt rood. Zet de grens terug.
4. Laat de service de repository oproepen vóór de controle op het bedrag. De test met het negatieve bedrag wordt rood, ook al gooit de service nog altijd de juiste uitzondering: `Verify` met `Times.Never` merkt het. Zet het terug.
5. Zet in je PUT de controle op `ModelState` vóór de controle of de lijn bestaat. Enkel de test met de lijn die niet bestaat wordt rood: ze krijgt nu <code style="color:#f08c00;font-weight:600">400</code> in plaats van <code style="color:#f08c00;font-weight:600">404</code>. Zet het terug.
6. Draai alles nog één keer. Twaalf tests, allemaal groen.
