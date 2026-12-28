# 11_04

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Unit tests met NUnit en Moq &nbsp;·&nbsp; Dierenasiel &nbsp;·&nbsp; niveau <span style="color:#37b24d">●○○</span> &nbsp;·&nbsp; ±2 uur

## Leerdoel

Na deze oefening kan je een NUnit-testproject naast je API zetten, en een kleine methode testen volgens Arrange, Act, Assert, met `[TestCase]` voor meerdere invoerwaarden en `Throws` voor een uitzondering.

Je leert met Moq je Unit of Work en je repositories vervangen door nep-objecten, zodat je een controller test zonder database, en met `Verify` nakijken wat de controller ermee deed.

Daarnaast test je de regel uit 10_04 die bij een PUT anders rekent dan bij een POST, en merk je dat een test pas iets waard is als hij rood kan worden.

## 

## Opdracht

Elke wijziging aan de API testen de vrijwilligers vandaag met de hand, in Scalar. Ze willen met één klik weten of de regel over volle verblijven nog klopt.

Jouw taak is om een testproject naast je API te zetten, een klasse te maken die de vrije plaatsen van een verblijf berekent, en die klasse en je controller voor de dieren te testen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_04. Je API verandert in deze oefening bijna niet: er komt één klasse bij, in punt 3. Alle endpoints blijven antwoorden zoals in 10_04.

---

### 2. Het testproject

Voeg aan je solution een **NUnit Test Project** toe, voor .NET 10. Noem het naar je API, met `.Tests` erachter. Geef het een verwijzing naar je API, en installeer Moq in het testproject.

> [!TIP]
> Je leerboek toont elke stap in les 11 van Boek 2, in Visual Studio en in de terminal.

---

### 3. Een klasse om te rekenen

Maak in je API een map `Services`, met een klasse `PlaatsCalculator` en deze publieke methode:

```csharp
int BerekenVrijePlaatsen(int capaciteit, int aantalDieren)
```

De methode geeft de capaciteit min het aantal dieren, en nooit minder dan 0. Een capaciteit van 0 of hoger en een aantal van 0 of hoger zijn toegestaan. Is een van beide negatief, dan gooit de methode een `ArgumentOutOfRangeException`.

> [!NOTE]
> Je API rekent `vrijePlaatsen` in 09_04 al uit. Laat de details die calculator gebruiken, dan test je meteen wat de client ziet.

---

### 4. Tests voor de calculator

Maak in het testproject een klasse `PlaatsCalculatorTests`. Gebruik `[TestCase]` voor deze situaties:

| Capaciteit | Dieren | Verwacht |
| ---: | ---: | ---: |
| 6 | 2 | 4 |
| 4 | 4 | 0 |
| 2 | 3 | 0 |
| 5 | 0 | 5 |

Test daarnaast apart dat een negatieve capaciteit en een negatief aantal dieren elk een `ArgumentOutOfRangeException` geven.

---

### 5. Tests voor de controller van de dieren

Maak in het testproject een klasse met de naam van je controller en `Tests` erachter. Maak in `[SetUp]` de mocks voor je Unit of Work en voor de repositories die de controller gebruikt, stel de Unit of Work in, en maak de controller.

Schrijf minstens deze tests:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een onbekend dier opvragen, met `[TestCase(0)]` en `[TestCase(99)]` | de repository geeft `null` | `NotFoundResult`, zonder body |
| een dier toevoegen aan een verblijf met plaats | verblijf 3 bestaat, capaciteit 5, 1 dier | `CreatedAtActionResult`; `Add` en `SaveChangesAsync` elk precies één keer |
| een dier toevoegen aan een vol verblijf | verblijf 5 bestaat, capaciteit 2, 2 dieren | een fout bij `VerblijfId`; `SaveChangesAsync` nooit |
| een dier bijwerken dat al in een vol verblijf woont, zonder te verhuizen | dier 8 woont in verblijf 5, capaciteit 2, 2 dieren | `NoContentResult`; `SaveChangesAsync` precies één keer |
| een dier bijwerken naar een vol verblijf | dier 7 woont in verblijf 3, de body kiest verblijf 5 | een fout bij `VerblijfId`; `SaveChangesAsync` nooit |

Gebruik de namen van je eigen repositories en methodes: wat je controller oproept om een verblijf te vinden en zijn dieren te tellen, zet je in de `Setup`.

> [!IMPORTANT]
> In een unit test heeft het antwoord van `ValidationProblem()` geen statuscode. Kijk na dat het een `ObjectResult` is met een `ValidationProblemDetails`, en dat `Errors` de sleutel `VerblijfId` bevat.

> [!WARNING]
> Een mock die je niet instelt, geeft voor een `Task<int>` gewoon `0`, en voor een object `null`. Vergeet je bij het volle verblijf te zeggen hoeveel dieren er wonen, dan lijkt het verblijf leeg, en wordt je test rood om de verkeerde reden.

---

### 6. Alles samen: elke test moet kunnen falen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een test die nooit rood wordt, bewijst niets. Je draait alle tests, breekt daarna telkens één ding in je API, en kijkt welke test het merkt.

#### Testscenario

1. Klik in de Test Explorer op *Run All*. Je ziet twaalf tests, allemaal groen: zes voor de calculator en zes voor de controller.
2. Haal in je controller de uitzondering voor een dier dat in hetzelfde verblijf blijft weg, zodat de PUT altijd naar de capaciteit kijkt. Enkel de test van het dier dat niet verhuist, wordt rood. Zet het terug.
3. Haal de controle op de capaciteit helemaal weg. De twee tests die een fout bij `VerblijfId` verwachten, worden rood. De test van het dier dat niet verhuist, blijft groen. Zet de controle terug.
4. Laat `BerekenVrijePlaatsen` gewoon `capaciteit - aantalDieren` teruggeven. Enkel de `[TestCase]` met capaciteit 2 en 3 dieren wordt rood. Zet het terug.
5. Draai alles nog één keer. Twaalf tests, allemaal groen.
6. Start je API. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> verblijven/2/details</code> geeft nog altijd `"vrijePlaatsen": 2`, zoals in 09_04.
