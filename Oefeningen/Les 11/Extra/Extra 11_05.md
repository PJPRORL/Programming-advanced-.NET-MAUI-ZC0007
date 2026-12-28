# 11_05

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Unit tests met regels, grenzen en twee mocks &nbsp;·&nbsp; Fietsverhuur &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je een klasse met meerdere regels en grenswaarden testen, zoals de schoolopgaven met de fietsenwinkel en de bibliotheek: elke regel krijgt haar eigen tests, en de grenzen het meest.

Je leert in een test nakijken wat de controller met een object deed, ook wat hij níet mocht veranderen, en het verschil tussen een vaste waarde en `It.IsAny<T>()` in een `Verify`.

Daarnaast merk je dat één test één ding nakijkt: een test die alles tegelijk wil bewijzen, zegt je bij een fout niet wat er misliep.

## 

## Opdracht

De balie geeft een weekkorting aan wie een fiets langer huurt. De regels zijn net ingewikkeld genoeg om ze fout te programmeren. En de regels uit 10_05 moeten blijven werken, ook na de volgende wijziging.

Jouw taak is om een testproject naast je API te zetten, een klasse te maken die de huurprijs berekent, en die klasse en je controllers voor de fietsen en de uitrusting te testen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_05. Je API verandert in deze oefening bijna niet: er komt één klasse bij, in punt 3. Alle endpoints blijven antwoorden zoals in 10_05.

Voeg een NUnit-testproject toe, voor .NET 10, met een verwijzing naar je API en met Moq, zoals in 11_04.

---

### 2. Mapster in je tests

Je controllers mappen met `Adapt`. Gebruikt een mapping een regel uit je `MapperProfile`, dan kent je test die regel niet: Program.cs draait niet in een unit test. Laat je testklasse daarom in `[OneTimeSetUp]` je `MapperProfile` laden, zoals in les 11 van Boek 2.

---

### 3. Een klasse met regels

Maak in je API een map `Services`, met een klasse `HuurprijsCalculator` en deze publieke methode:

```csharp
decimal BerekenPrijs(decimal prijsPerDag, int aantalDagen)
```

De regels:

- de prijs is de prijs per dag maal het aantal dagen;
- vanaf 7 dagen krijgt de klant 15% korting op het totaal;
- de korting is nooit meer dan € 20,00;
- bij 0 dagen is de prijs € 0,00;
- een negatieve prijs per dag of een negatief aantal dagen geeft een `ArgumentOutOfRangeException`.

De methode rondt niet af.

---

### 4. Tests voor de calculator

Maak een klasse `HuurprijsCalculatorTests`. Gebruik `[TestCase]` waar meerdere waarden dezelfde regel nakijken, en geef elke test een naam die zegt welke regel hij test. Test minstens:

| Prijs per dag | Dagen | Verwacht | Welke regel |
| ---: | ---: | ---: | --- |
| 12.50 | 1 | 12.50 | geen korting |
| 12.50 | 6 | 75.00 | net geen korting |
| 12.50 | 7 | 74.375 | 15% korting |
| 30.00 | 10 | 280.00 | korting van 45,00, begrensd op 20,00 |
| 18.00 | 0 | 0.00 | niets gehuurd |

Test daarnaast apart dat een negatieve prijs per dag en een negatief aantal dagen elk een `ArgumentOutOfRangeException` geven.

> [!NOTE]
> `74.375` heeft drie cijfers na de komma. Dat is geen fout: de methode rondt niet af, en een `decimal` rekent exact. Afronden doet de kassa, niet deze methode.

---

### 5. Tests voor de controllers

Maak een testklasse per controller. Maak in `[SetUp]` verse mocks, zodat geen test afhangt van een andere.

Voor de controller van de uitrusting:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een koppeling met een fiets en een accessoire die niet bestaan | geen van beide bestaat | twee fouten in `Errors`: `FietsId` en `AccessoireId`; `Add` nooit opgeroepen |
| een koppeling met een verhuurde fiets | fiets 3 bestaat en is niet beschikbaar, accessoire 2 bestaat | een fout bij `FietsId`; `SaveChangesAsync` nooit |
| een geldige koppeling | fiets 5 is beschikbaar, accessoire 2 bestaat, ze zijn nog niet gekoppeld | `CreatedAtActionResult`, met de details-DTO: `FietsType` `stadsfiets` en `AccessoireNaam` `helm`; `SaveChangesAsync` precies één keer |
| de controle op de fiets kijkt de juiste Id na | fiets 9 bestaat niet | `Verify` dat de fiets precies één keer werd opgevraagd, met `9` |

Voor de controller van de fietsen:

| Test | Arrange | Verwacht |
|------|---------|----------|
| een verhuurde fiets bijwerken | fiets 3 bestaat en is niet beschikbaar | `NoContentResult`; de fiets die je mock teruggaf, heeft de nieuwe framemaat, en is nog altijd niet beschikbaar |
| een onbekende fiets bijwerken | de repository geeft `null` | `NotFoundResult`; `SaveChangesAsync` nooit |

> [!TIP]
> Je mock geeft een fietsobject terug dat je zelf in de Arrange maakte. Na de Act kan je in je Assert gewoon naar dat object kijken: `Adapt(bestaand)` veranderde precies dat object.

> [!WARNING]
> Heeft de details-DTO in je test lege namen, dan kent je mock de navigation properties niet. Geef in je `Setup` een koppeling terug waarin `Fiets` en `Accessoire` ingevuld zijn, zoals je details-endpoint ze ophaalt.

---

### 6. Alles samen: één wijziging, één rode test

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Je draait alle tests, en breekt daarna telkens één ding. Kijk telkens of enkel de test rood wordt die over dat ene ding gaat.

#### Testscenario

1. Klik in de Test Explorer op *Run All*. Je ziet dertien tests, allemaal groen: zeven voor de calculator en zes voor de controllers.
2. Haal in `HuurprijsCalculator` de grens van € 20,00 weg. Enkel de test met 10 dagen wordt rood. Zet de grens terug.
3. Laat de korting beginnen vanaf 6 dagen in plaats van 7. Enkel de test met 6 dagen wordt rood. Zet het terug.
4. Laat in je controller voor de fietsen een PUT de fiets ook beschikbaar maken. Enkel de test met de verhuurde fiets wordt rood. Had je in die test een beschikbare fiets gekozen, dan bleef ze groen: kies je testgegevens zo dat een fout zichtbaar wordt. Zet je controller terug.
5. Laat je eigen controle voor een koppeling stoppen bij de eerste fout. Enkel de test met twee fouten wordt rood. Zet het terug.
6. Draai alles nog één keer. Dertien tests, allemaal groen.
