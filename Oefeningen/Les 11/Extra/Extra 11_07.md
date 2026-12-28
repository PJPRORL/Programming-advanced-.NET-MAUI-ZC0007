# 11_07

<b>Hoofdstuk 11</b> &nbsp;·&nbsp; Unit tests met NUnit en Moq, in examenstijl &nbsp;·&nbsp; Herstelplaats &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je met Moq de afhankelijkheden van een controller vervangen door voorspelbare mocks, en met NUnit zowel de uitkomst als de relevante interacties van die controller testen. Zoals op het examen: één opgave, in de stijl van de schoolopgaven.

## 

## Opdracht

De herstelplaats wil zeker zijn dat de regels uit 10_07 blijven werken. Maak een NUnit-testproject naast je project `WebApi`, met een testklasse `HerstellingenControllerTests`.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 10_07. Je API verandert in deze oefening niet.

Voeg een NUnit-testproject `WebApi.Tests` toe, voor .NET 10, met een verwijzing naar `WebApi` en met Moq. Gebruik Moq voor je Unit of Work en zijn repositories; tests mogen geen echte database gebruiken.

---

### 2. De tests

Test `HerstellingenController` rechtstreeks: roep de methodes van de controller op, en controleer het publieke resultaat en de interacties met de mocks. Test minimaal:

1. Een nieuwe herstelling met een technieker die niet bestaat, geeft een `ValidationProblemDetails` met de sleutel `TechniekerId`. Er wordt niets toegevoegd.
2. Een nieuwe herstelling bij een technieker met twee openstaande herstellingen, geeft een `ValidationProblemDetails` met de sleutel `TechniekerId`. `SaveChangesAsync` wordt nooit opgeroepen.
3. Een geldige nieuwe herstelling geeft `CreatedAtActionResult`, met een read-DTO met status `Ontvangen`. `SaveChangesAsync` wordt precies één keer opgeroepen.
4. Herstelling 6 bijwerken met haar eigen technieker, die twee openstaande herstellingen heeft, geeft `NoContentResult`.
5. Herstelling 1 bijwerken met technieker 2, die twee openstaande herstellingen heeft, geeft een `ValidationProblemDetails` met de sleutel `TechniekerId`. Herstelling 1 houdt technieker 1.
6. Een herstelling bijwerken die niet bestaat, terwijl `ModelState` een fout heeft bij `KlantNaam`, geeft `NotFoundResult`.
7. Een onderdeel toevoegen aan herstelling 4, die afgehaald is, geeft een `ValidationProblemDetails` met de sleutel `Herstelling`.
8. Onderdeel 4 toevoegen aan herstelling 1, met aantal 2, geeft `CreatedAtActionResult`, met een `HerstelOnderdeelDto` met `OnderdeelNaam` `Ventilator 120 mm` en `TotaalPrijs` `24.50`.
9. Bij test 2 wordt het aantal openstaande herstellingen precies één keer opgevraagd, voor technieker `2`.

Geef de mock per test het benodigde antwoord. Tests mogen niet van elkaars instellingen of uitvoervolgorde afhangen: maak de mocks en de controller in `[SetUp]`.

Een unit test voert geen Data Annotations uit. Een foute body simuleer je door in de Arrange een fout toe te voegen aan de `ModelState` van de controller.

---

### 3. Alles samen: elke regel een test

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Elke regel van 10_07 heeft nu een test die rood wordt als iemand de regel breekt.

#### Testscenario

1. Klik in de Test Explorer op *Run All*. Je ziet negen tests, allemaal groen.
2. Laat `POST /herstellingen` de status niet invullen, zodat ze leeg blijft. Enkel test 3 wordt rood. Zet het terug.
3. Haal de uitzondering voor de eigen technieker weg uit je PUT. Enkel test 4 wordt rood. Zet ze terug.
4. Zet in je PUT de controle op `ModelState` vóór de controle of de herstelling bestaat. Enkel test 6 wordt rood. Zet het terug.
5. Reken in `POST /herstellingen/{id}/onderdelen` de totaalprijs met het aantal 1 in plaats van het echte aantal. Enkel test 8 wordt rood. Zet het terug.
6. Draai alles nog één keer. Negen tests, allemaal groen.
