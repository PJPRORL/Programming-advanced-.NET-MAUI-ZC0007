# 11_01

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Unit tests met NUnit en Moq &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#37b24d">●○○</span> &nbsp;·&nbsp; ±2 uur

## Leerdoel

Na deze oefening kan je een NUnit-testproject naast je API zetten, en een kleine methode testen volgens Arrange, Act, Assert, met `[TestCase]` voor meerdere invoerwaarden en `Throws` voor een uitzondering.

Je leert met Moq je Unit of Work en je repositories vervangen door nep-objecten, zodat je een controller test zonder database, en met `Verify` nakijken wat de controller ermee deed.

Daarnaast merk je dat een test pas iets waard is als hij rood kan worden: je breekt je eigen code, en kijkt welke test het merkt.

## 

## Opdracht

Elke wijziging aan de API testen de ontwikkelaars vandaag met de hand, in Scalar, met een database die ze telkens opnieuw opbouwen. Ze willen met één klik weten of alles nog werkt.

Jouw taak is om een testproject naast je API te zetten, een klasse te maken die de waarde van een voorraad berekent, en die klasse en je `ArtikelController` te testen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_01. Je API verandert in deze oefening bijna niet: er komt één klasse bij, in punt 3. Alle endpoints blijven antwoorden zoals in 10_01.

---

### 2. Het testproject

Voeg aan je solution een **NUnit Test Project** toe, voor .NET 10. Noem het naar je API, met `.Tests` erachter. Geef het een verwijzing naar je API, en installeer Moq in het testproject.

De verwijzing loopt van het testproject naar je API, nooit andersom. NUnit en Moq horen enkel in het testproject.

> [!TIP]
> Je leerboek toont elke stap in les 11 van Boek 2, in Visual Studio en in de terminal.

---

### 3. Een klasse om te rekenen

Maak in je API een map `Services`, met een klasse `VoorraadCalculator` en deze publieke methode:

```csharp
decimal BerekenVoorraadwaarde(decimal prijs, int aantalOpVoorraad)
```

De methode geeft `prijs × aantalOpVoorraad`, zonder afronding. Een prijs van 0 of hoger en een voorraad van 0 of hoger zijn toegestaan. Is een van beide negatief, dan gooit de methode een `ArgumentOutOfRangeException`.

---

### 4. Tests voor de calculator

Maak in het testproject een map `Services`, met een klasse `VoorraadCalculatorTests`. Schrijf je tests volgens Arrange, Act, Assert, en gebruik `[TestCase]` voor deze situaties:

| Prijs | Voorraad | Verwacht |
| ---: | ---: | ---: |
| 389.00 | 0 | 0.00 |
| 229.50 | 3 | 688.50 |
| 12.50 | 4 | 50.00 |
| 0.00 | 5 | 0.00 |

Test daarnaast apart dat een negatieve prijs en een negatieve voorraad elk een `ArgumentOutOfRangeException` geven.

> [!WARNING]
> `[TestCase(389.00m, 0, 0.00m)]` bouwt niet: CS0182. Een attribuut aanvaardt geen `decimal`. Lees in les 11 van Boek 2 hoe je dat oplost.

---

### 5. Tests voor ArtikelController

Maak in het testproject een map `Controllers`, met een klasse `ArtikelControllerTests`. Maak in `[SetUp]` de mocks voor je Unit of Work en voor de repositories die `ArtikelController` gebruikt, stel de Unit of Work in zodat ze die repositories teruggeeft, en maak de controller. Een logger geef je mee met `Mock.Of`.

Schrijf minstens deze tests:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een bestaand artikel opvragen | de repository geeft artikel 4 | `OkObjectResult`, met een read-DTO met de naam `Ryzen 7 7800X3D` |
| een onbekend artikel opvragen, met `[TestCase(0)]` en `[TestCase(99)]` | de repository geeft `null` | `NotFoundObjectResult`, met <code style="color:#845ef7">We vonden geen artikel met Id <span style="color:#e64980"><b>{id}</b></span>.</code> |
| een geldig artikel toevoegen | de leverancier bestaat | `CreatedAtActionResult`; `Add` en `SaveChangesAsync` elk precies één keer opgeroepen |
| een artikel toevoegen bij een leverancier die niet bestaat | de leverancier bestaat niet | een fout bij `LeverancierId`; `SaveChangesAsync` nooit opgeroepen |

Gebruik de namen van je eigen repositories en methodes: wat je `GetById` oproept, zet je in de `Setup`.

> [!IMPORTANT]
> In een unit test heeft het antwoord van `ValidationProblem()` geen statuscode: er is geen echt verzoek. Kijk na dat het een `ObjectResult` is met een `ValidationProblemDetails`, en dat `Errors` de sleutel `LeverancierId` bevat. les 11 van Boek 2 legt uit waarom.

> [!NOTE]
> Een unit test kijkt de Data Annotations van een write-DTO niet na: die lopen enkel in een echt verzoek. Een test met een lege naam zou dus gewoon <code style="color:#37b24d;font-weight:600">201</code> geven. Dat test je in Scalar, zoals in 10_01.

---

### 6. Alles samen: elke test moet kunnen falen

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een test die nooit rood wordt, bewijst niets. Je draait alle tests, breekt daarna telkens één ding in je API, en kijkt welke test het merkt.

#### Testscenario

1. Bouw met Ctrl+Shift+B en klik in de Test Explorer op *Run All*. Je ziet elf tests, allemaal groen: vier `[TestCase]`'s en twee uitzonderingen voor de calculator, en vijf tests voor de controller, want elke `[TestCase]` telt apart.
2. Haal in `Create` van `ArtikelController` de regel met `SaveChangesAsync` weg. Draai alles opnieuw. Enkel de test die een geldig artikel toevoegt, wordt rood, met een melding van Moq dat `SaveChangesAsync` 0 keer werd opgeroepen in plaats van 1 keer. Zet de regel terug.
3. Haal de controle op de leverancier weg uit `Create`. Enkel de test met de leverancier die niet bestaat, wordt rood. Zet de controle terug.
4. Haal in `VoorraadCalculator` de controle op een negatieve waarde weg. De twee tests voor de uitzonderingen worden rood. Zet de controle terug.
5. Draai alles nog één keer. Elf tests, allemaal groen.
6. Start je API. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/artikel/4</code> geeft nog altijd hetzelfde als in 10_01: je tests veranderden niets aan wat de client ziet.
