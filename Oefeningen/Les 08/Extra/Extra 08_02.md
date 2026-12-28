# 08_02

<b>Hoofdstuk 08</b> &nbsp;·&nbsp; Twee niveaus diep met ThenInclude &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je met `Include` en `ThenInclude` gegevens over twee niveaus mee ophalen: door een tussentabel heen, naar het model aan de andere kant.

Je leert die methodes in specifieke repositories zetten en ze via je Unit of Work bereiken, en je leest in je terminal na dat alles in één query gebeurt.

Zoals de schoolopgaven van hoofdstuk 8 krijgt elke methode een naam als `Get…Met…Async`, geeft ze `null` als er niets is, en een lege lijst in plaats van `null`. En voor je `Include` gebruikt, zie je eerst het N+1-probleem in je terminal.

Daarnaast merk je hoe `IgnoreCycles` een cyclus afbreekt die door een tussentabel loopt.

## 

## Opdracht

Een klant aan de balie wil weten welke ventilatoren in zijn behuizing passen, met merk en prijs erbij. Vandaag ziet de balie enkel compatibiliteiten met een ventilatorId, en zoekt ze de rest er zelf bij.

Jouw taak is om drie endpoints te maken die een compatibiliteit, een ventilator of een behuizing teruggeven, samen met alles wat erbij hoort, telkens met één query naar de database.

Via de API moet de inkoopafdeling, net als in 07_02, ventilatoren kunnen beheren, vervangen en koppelen, behuizingen uit het gamma halen en de historiek nalezen. Daarnaast moet ze:

1. één compatibiliteit kunnen opvragen, met haar behuizing en haar ventilator;
2. één ventilator kunnen opvragen, met de behuizingen waarin hij past;
3. één behuizing kunnen opvragen, met de ventilatoren die erin passen.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 07_02. Alle endpoints uit die oefening blijven werken, met dezelfde controles, dezelfde berichten en dezelfde JSON. Daar blijven de navigation properties `null`: enkel de nieuwe endpoints vullen ze.

Je modellen en je database veranderen in deze oefening niet. De startgegevens blijven die van 06_02.

---

### 2. Het ERD en de cycli

Maak in de map van je project een bestand `ERD.md`. Beschrijf daarin elke relatie van je database met haar cardinaliteiten, in dezelfde vorm als het ERD in les 08: één regel per relatie, met een korte uitleg. Vermeld ook welk model los staat.

Stel daarna in Program.cs de JSON-serializer zo in dat hij circulaire referenties negeert, zoals les 08 dat doet.

> [!WARNING]
> Les 08 noemt dit zelf een tijdelijke oplossing: op het examen volstaat ze niet. In hoofdstuk 09 haal je deze instelling weer weg.

Het ophalen met `Include` gebeurt in specifieke repositories, niet in de generieke: wat je mee ophaalt, hangt af van het model. Laat je Unit of Work telkens het specifieke type teruggeven.

---

### 3. De repository-methodes

Zoals in de schoolopgaven van hoofdstuk 8 krijgt elke methode die gerelateerde gegevens meelaadt, een eigen naam in een specifieke repository:

| Methode | In | Parameters | Geeft terug |
|---------|----|------------|-------------|
| `GetCompatibiliteitMetDetailsAsync` | `ICompatibiliteitRepository` | `int id` | `Task<Compatibiliteit?>` |
| `GetVentilatorMetBehuizingenAsync` | `IVentilatorRepository` | `int id` | `Task<Ventilator?>` |
| `GetBehuizingMetVentilatorenAsync` | `IBehuizingRepository` | `int id` | `Task<Behuizing?>` |

| Methode | Laadt mee, in één query |
|---------|-------------------------|
| `GetCompatibiliteitMetDetailsAsync` | de behuizing en de ventilator van de compatibiliteit |
| `GetVentilatorMetBehuizingenAsync` | alle compatibiliteiten van de ventilator, elk met haar behuizing, met `Include` en `ThenInclude` |
| `GetBehuizingMetVentilatorenAsync` | alle compatibiliteiten van de behuizing, elk met haar ventilator, met `Include` en `ThenInclude` |

De repositories moeten:

- de `protected _context` uit de generieke klasse gebruiken, en de standaardbewerkingen niet opnieuw schrijven;
- `null` teruggeven als er niets met die Id is: de <code style="color:#f08c00;font-weight:600">404</code> hoort in de controller, niet in de repository;
- een lege lijst teruggeven als er niets mee te laden valt, geen `null`;
- `Include` gebruiken vóór `FirstOrDefaultAsync`. `FindAsync` kan geen `Include`.

Je Unit of Work gaf in 07_02 al de specifieke types terug. Daar verandert niets aan.

> [!WARNING]
> Een relatie die je vergeet mee te laden, geeft geen fout: de navigation property blijft gewoon `null`. Kijk na elk endpoint of alles wat je verwacht, ook echt in je JSON staat.

---

### 4. Een compatibiliteit met haar twee kanten

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/compatibiliteit/<span style="color:#e64980"><b>{id}</b></span>/details</code>

- De compatibiliteit bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> met <code style="color:#845ef7">We vonden geen compatibiliteit met Id <span style="color:#e64980"><b>{id}</b></span>.</code>
- Anders: <code style="color:#37b24d;font-weight:600">200 OK</code> met de compatibiliteit, en daarin haar behuizing en haar ventilator.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/compatibiliteit/4/details</code> geeft als resultaat:

```json
{
  "id": 4,
  "behuizingId": 2,
  "behuizing": { "id": 2, "naam": "Airflow Mini", "formaat": "mini tower", "compatibiliteiten": [null] },
  "ventilatorId": 3,
  "ventilator": { "id": 3, "merk": "Corsair", "afmetingInMm": 120, "verlichting": "RGB", "prijs": 34.9, "compatibiliteiten": [null] },
  "aantalPlaatsen": 2
}
```

> [!NOTE]
> Die `[null]` is geen fout. Entity Framework Core vult de lijsten van de behuizing en de ventilator zelf aan met wat het in dit verzoek al opgehaald heeft. Hier is dat enkel de compatibiliteit, en die compatibiliteit is het begin van je JSON. `IgnoreCycles` schrijft ze daarom niet opnieuw uit, maar zet er `null`. In les 09 los je dat netter op.

---

### 5. Een ventilator met zijn behuizingen

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/ventilator/<span style="color:#e64980"><b>{id}</b></span>/details</code>

- De ventilator bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> met <code style="color:#845ef7">We vonden geen ventilator met Id <span style="color:#e64980"><b>{id}</b></span>.</code>
- Anders: <code style="color:#37b24d;font-weight:600">200 OK</code> met de ventilator, en daarin al zijn compatibiliteiten, elk met haar behuizing. Een ventilator die nergens in past, heeft een lege lijst.

<code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/2/details</code> geeft als resultaat:

```json
{
  "id": 2,
  "merk": "be quiet!",
  "afmetingInMm": 140,
  "verlichting": "geen",
  "prijs": 24.9,
  "compatibiliteiten": [
    {
      "id": 2, "behuizingId": 1, "ventilatorId": 2, "ventilator": null, "aantalPlaatsen": 2,
      "behuizing": { "id": 1, "naam": "Silent Base", "formaat": "midi tower", "compatibiliteiten": [null] }
    },
    {
      "id": 5, "behuizingId": 3, "ventilatorId": 2, "ventilator": null, "aantalPlaatsen": 4,
      "behuizing": { "id": 3, "naam": "Studio XL", "formaat": "big tower", "compatibiliteiten": [null] }
    }
  ]
}
```

De volgorde van de compatibiliteiten binnen een ventilator ligt niet vast.

---

### 6. Eerst zonder Include: het N+1-probleem

Zoals de schoolopgave 8.1 begint, bouw je <span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/behuizing/<span style="color:#e64980"><b>{id}</b></span>/details</code> eerst zonder `Include`. Haal de behuizing op met `GetByIdAsync`, daarna haar compatibiliteiten met `GetCompatibiliteitenAsync` uit 07_02, en daarna per compatibiliteit haar ventilator met `GetByIdAsync`.

Kijk in je terminal hoeveel query's één verzoek kost: voor behuizing 1 zijn dat er vier, één voor de behuizing, één voor haar compatibiliteiten en één per ventilator. Dat is het N+1-probleem: één query voor de lijst, en daarna één per item.

> [!NOTE]
> Je JSON is toch volledig. Entity Framework Core koppelt objecten die het in hetzelfde verzoek volgt zelf aan elkaar. Dat heet *fix-up*. Het werkt, maar het kost een query per object.

Noteer het aantal in je `ERD.md`, onder je relaties. Bouw het endpoint daarna opnieuw, zoals het volgende punt het vraagt, met de methode uit punt 3, en noteer het aantal opnieuw.

---

### 7. Alles samen: een behuizing met haar ventilatoren

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

<span style="background:#1c7ed6;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>GET</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/behuizing/<span style="color:#e64980"><b>{id}</b></span>/details</code>

- De behuizing bestaat niet: <code style="color:#f08c00;font-weight:600">404 Not Found</code> met <code style="color:#845ef7">We vonden geen behuizing met Id <span style="color:#e64980"><b>{id}</b></span>.</code>
- Anders: <code style="color:#37b24d;font-weight:600">200 OK</code> met de behuizing, en daarin al haar compatibiliteiten, elk met haar ventilator, zoals in punt 5 maar van de andere kant bekeken. Een behuizing zonder compatibiliteiten heeft een lege lijst.

> [!IMPORTANT]
> Je API stuurt voor dit verzoek precies één query naar de database, net als bij punt 4 en 5. Kijk in je terminal: Entity Framework Core toont elke query die het uitvoert. Zie je er meer, lees dan nog eens wat les 07 over het N+1-probleem zegt.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/compatibiliteit/4/details</code> en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/2/details</code> geven de JSON uit punt 4 en 5.
2. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/behuizing/1/details</code> geeft behuizing 1 met de compatibiliteiten 1 en 2. Daarin zit ventilator 1 (`Noctua`) met 3 plaatsen, en ventilator 2 (`be quiet!`) met 2 plaatsen. Elke ventilator heeft `"compatibiliteiten": [null]`, en elke compatibiliteit `"behuizing": null`. In je terminal staat bij dit verzoek één query.
3. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/compatibiliteit/99/details</code>, <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/99/details</code> en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/behuizing/99/details</code> geven <code style="color:#f08c00;font-weight:600">404</code>, met het bericht uit punt 4, 5 en 7.
4. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/2</code> geeft nog altijd `"compatibiliteiten": null`, net als in 07_02.
5. Vervang ventilator 1 door de ventilator uit stap 5 van 06_02. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, en de nieuwe ventilator heeft Id 5. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/behuizing/1/details</code> toont nu ventilator 5 in compatibiliteit 1.
6. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/5/details</code> geeft de compatibiliteiten 1 en 3, met de behuizingen 1 en 2.
7. Haal compatibiliteit 6 weg en verwijder daarna ventilator 4. Je krijgt telkens <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/4/details</code> geeft <code style="color:#f08c00;font-weight:600">404</code>, en <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/behuizing/3/details</code> geeft enkel compatibiliteit 5, met ventilator 2.
8. Haal behuizing 2 uit het gamma, met het endpoint uit 07_02. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/5/details</code> geeft nu enkel compatibiliteit 1. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/3/details</code> geeft `"compatibiliteiten": []`.
9. Open je `ERD.md`. Staat elke relatie erin, met aan beide kanten de juiste cardinaliteit, en het model dat los staat?
10. Open je `ERD.md`. Staat het aantal query's van het N+1-probleem erbij, voor en na `Include`?
