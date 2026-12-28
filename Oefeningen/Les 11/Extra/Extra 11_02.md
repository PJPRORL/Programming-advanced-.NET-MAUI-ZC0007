# 11_02

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Unit tests met regels, grenzen en twee mocks &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je een klasse met meerdere regels en grenswaarden testen, zoals de schoolopgave met de bibliotheek: elke regel krijgt haar eigen tests, en de grenzen het meest.

Je leert in één test meerdere mocks nakijken: wat de controller teruggaf, wat hij bewaarde, en wat hij niet in de historiek schreef. Je leert ook het verschil tussen een vaste waarde en `It.IsAny<T>()` in een `Verify`.

Daarnaast merk je dat één test één ding nakijkt: een test die alles tegelijk wil bewijzen, zegt je bij een fout niet wat er misliep.

## 

## Opdracht

De inkoopafdeling geeft korting wie veel ventilatoren tegelijk bestelt. De regels zijn net ingewikkeld genoeg om ze fout te programmeren. En de controles uit 10_02 moeten blijven werken, ook na de volgende wijziging.

Jouw taak is om een testproject naast je API te zetten, een klasse te maken die de prijs van een bundel ventilatoren berekent, en die klasse en je controllers voor de koppelingen en de ventilatoren te testen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_02. Je API verandert in deze oefening bijna niet: er komt één klasse bij, in punt 3. Alle endpoints blijven antwoorden zoals in 10_02.

Voeg een NUnit-testproject toe, voor .NET 10, met een verwijzing naar je API en met Moq, zoals in 11_01.

---

### 2. Mapster in je tests

Je controllers mappen met `Adapt`. Gebruikt een mapping een regel uit je `MapperProfile`, dan kent je test die regel niet: Program.cs draait niet in een unit test. Laat je testklasse daarom in `[OneTimeSetUp]` je `MapperProfile` laden, zoals in les 11 van Boek 2.

---

### 3. Een klasse met regels

Maak in je API een map `Services`, met een klasse `BundelprijsCalculator` en deze publieke methode:

```csharp
decimal BerekenPrijs(decimal stukprijs, int aantal)
```

De regels:

- de prijs is de stukprijs maal het aantal;
- vanaf 4 stuks krijgt de klant 10% korting op het totaal;
- de korting is nooit meer dan € 15,00;
- bij 0 stuks is de prijs € 0,00;
- een negatieve stukprijs of een negatief aantal geeft een `ArgumentOutOfRangeException`.

De methode rondt niet af.

---

### 4. Tests voor de calculator

Maak een klasse `BundelprijsCalculatorTests`. Gebruik `[TestCase]` waar meerdere waarden dezelfde regel nakijken, en geef elke test een naam die zegt welke regel hij test. Test minstens:

| Stukprijs | Aantal | Verwacht | Welke regel |
| ---: | ---: | ---: | --- |
| 29.90 | 1 | 29.90 | geen korting |
| 29.90 | 3 | 89.70 | net geen korting |
| 29.90 | 4 | 107.64 | 10% korting |
| 24.90 | 10 | 234.00 | korting van 24,90, begrensd op 15,00 |
| 24.90 | 0 | 0.00 | niets besteld |

Test daarnaast apart dat een negatieve stukprijs en een negatief aantal elk een `ArgumentOutOfRangeException` geven.

> [!TIP]
> Zet de tests van één regel bij elkaar, met `[TestCase]`. Wordt er later één rood, dan zie je aan de naam meteen welke regel stuk is.

---

### 5. Tests voor de controllers

Maak een testklasse per controller. Maak in `[SetUp]` verse mocks, zodat geen test afhangt van een andere.

Voor de controller van de koppelingen:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een koppeling met een behuizing en een ventilator die niet bestaan | geen van beide bestaat | twee fouten in `Errors`: `BehuizingId` en `VentilatorId`; `Add` nooit opgeroepen |
| een koppeling die al bestaat | behuizing 1 en ventilator 2 bestaan, en zijn al gekoppeld | een fout bij `VentilatorId`; `SaveChangesAsync` nooit |
| een geldige koppeling | behuizing 1 en ventilator 5 bestaan, en zijn nog niet gekoppeld | `CreatedAtActionResult`, met de details-DTO: `BehuizingNaam` `Silent Base` en `VentilatorMerk` `Arctic`; `SaveChangesAsync` precies één keer |
| de controle op de behuizing kijkt de juiste Id na | behuizing 9 bestaat niet | `Verify` dat de controle op het bestaan van een behuizing precies één keer werd opgeroepen, met `9` |

Voor de controller van de ventilatoren:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een ventilator bijwerken met een afmeting van 92 mm | ventilator 2 bestaat | een fout bij `AfmetingInMm`; er wordt niets in de historiek gezet |
| een geldige ventilator toevoegen | | `CreatedAtActionResult`; één regel in de historiek, met de actie `toegevoegd` |

> [!IMPORTANT]
> `Verify(r => r.ExistsAsync(9), Times.Once)` slaagt enkel als de controller precies `9` doorgaf. Met `It.IsAny<int>()` slaagt hij voor elke Id. Kies bewust: een vaste waarde als de waarde zelf het punt is, `It.IsAny` als het enkel gaat om óf er iets werd opgeroepen.

> [!WARNING]
> Heeft de details-DTO in je test lege namen, dan kent je mock de navigation properties niet. Geef in je `Setup` een koppeling terug waarin `Behuizing` en `Ventilator` ingevuld zijn, zoals je details-endpoint ze ophaalt.

---

### 6. Alles samen: één wijziging, drie tests

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Je draait alle tests, en breekt daarna telkens één ding. Kijk telkens of enkel de test rood wordt die over dat ene ding gaat.

#### Testscenario

1. Klik in de Test Explorer op *Run All*. Je ziet dertien tests, allemaal groen: zeven voor de calculator en zes voor de controllers.
2. Haal in `BundelprijsCalculator` de grens van € 15,00 weg. Enkel de test met 10 stuks wordt rood. Zet de grens terug.
3. Laat de korting beginnen vanaf 3 stuks in plaats van 4. Enkel de test met 3 stuks wordt rood. Zet het terug.
4. Laat in je controller voor de ventilatoren de regel in de historiek schrijven vóór de controle op de afmeting. Enkel de test met 92 mm wordt rood. Zet het terug.
5. Laat je eigen controle voor een koppeling stoppen bij de eerste fout. Enkel de test met twee fouten wordt rood. Zet het terug.
6. Draai alles nog één keer. Dertien tests, allemaal groen.
