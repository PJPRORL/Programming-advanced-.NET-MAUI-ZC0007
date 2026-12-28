# 10_02

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Write-DTO's, Data Annotations en eigen controles &nbsp;·&nbsp; PC-onderdelen &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je Data Annotations en eigen controles samen gebruiken: de annotaties voor wat in de body zelf staat, je eigen controles voor wat afhangt van de gegevens in je database.

Je leert alle fouten van één verzoek tegelijk teruggeven, en een write-DTO na het bewaren teruggeven als een read-DTO met de namen erbij, zoals de schoolopgave met de uitleendienst.

Daarnaast merk je in welke volgorde alles gebeurt: faalt een Data Annotation, dan start je methode niet, en komen je eigen controles niet aan bod.

## 

## Opdracht

De inkoopafdeling vult ventilatoren en koppelingen in via een formulier. Vandaag krijgt ze bij een fout één zin terug, en bij een behuizing die niet bestaat zelfs een <code style="color:#f03e3e;font-weight:600">500</code>. Ze wil alle fouten tegelijk zien, elk bij haar veld.

Jouw taak is om de write-DTO's uit 09_02 te laten nakijken met Data Annotations, de regels die je database nodig hebben in eigen controles te zetten, en een nieuwe koppeling meteen met de namen terug te geven.

Via de API moet de inkoopafdeling, net als in 09_02, ventilatoren kunnen beheren, vervangen en koppelen, behuizingen uit het gamma halen, de historiek nalezen en de details tonen. Daarnaast moet ze:

1. bij een fout in een formulier alle fouten tegelijk zien, elk bij haar veld;
2. na een nieuwe koppeling meteen de naam van de behuizing en het merk van de ventilator zien.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_02. Alle endpoints blijven werken, met dezelfde routes. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_02.

Vanaf deze oefening geeft elk endpoint met een write-DTO een <code style="color:#f08c00;font-weight:600">400</code> in de vorm van les 10: een lijst fouten per veld, in `errors`, met `ValidationProblem()`. In de testscenario's staat enkel wat er in `errors` hoort. Endpoints zonder write-DTO, zoals <span style="background:#e03131;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>DELETE</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/ventilator/<span style="color:#e64980"><b>{id}</b></span></code>, houden hun <code style="color:#f08c00;font-weight:600">400</code> met één zin.

---

### 2. De write-DTO van een ventilator

Zet op de write-DTO van een ventilator deze regels. Ze gelden voor <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/ventilator</code>, <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/ventilator/<span style="color:#e64980"><b>{id}</b></span></code> en <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/ventilator/vervang/<span style="color:#e64980"><b>{id}</b></span></code>.

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `merk` | verplicht, niet leeg | <code style="color:#845ef7">Een ventilator moet een merk hebben.</code> |
| `merk` | hoogstens 50 tekens | <code style="color:#845ef7">Het merk mag hoogstens 50 tekens lang zijn.</code> |
| `verlichting` | verplicht, niet leeg | <code style="color:#845ef7">Geef de verlichting, of geen.</code> |
| `verlichting` | hoogstens 20 tekens | <code style="color:#845ef7">De verlichting mag hoogstens 20 tekens lang zijn.</code> |
| `prijs` | van 0,01 tot en met 500 | <code style="color:#845ef7">De prijs ligt tussen 0,01 en 500 euro.</code> |

De regel over de afmeting kan geen enkele Data Annotation uit les 10 uitdrukken: enkel 120 of 140, niets ertussen. Die blijft een eigen controle, in punt 4.

---

### 3. De write-DTO van een koppeling

Zet op de write-DTO van <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/compatibiliteit</code> deze regels:

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `behuizingId` | minstens 1 | <code style="color:#845ef7">Kies een behuizing.</code> |
| `ventilatorId` | minstens 1 | <code style="color:#845ef7">Kies een ventilator.</code> |
| `aantalPlaatsen` | van 1 tot en met 10 | <code style="color:#845ef7">Een ventilator neemt 1 tot 10 plaatsen in.</code> |

---

### 4. Eigen controles, allemaal tegelijk

Schrijf in elke controller één private methode die alle eigen controles van een write-DTO doet, en elke fout met `ModelState.AddModelError()` bij haar veld zet. Stop niet bij de eerste fout: de client wil ze allemaal tegelijk zien. Daarna geeft je endpoint `ValidationProblem(ModelState)` terug als `ModelState` niet geldig is.

Voor een ventilator:

- de afmeting is geen 120 en geen 140: <code style="color:#845ef7">We verkopen enkel ventilatoren van 120 of 140 mm.</code>, bij `AfmetingInMm`.

Voor een koppeling:

- de behuizing bestaat niet: <code style="color:#845ef7">We vonden geen behuizing met Id <span style="color:#e64980"><b>{behuizingId}</b></span>.</code>, bij `BehuizingId`;
- de ventilator bestaat niet: <code style="color:#845ef7">We vonden geen ventilator met Id <span style="color:#e64980"><b>{ventilatorId}</b></span>.</code>, bij `VentilatorId`;
- bestaan ze allebei, maar zijn ze al gekoppeld: <code style="color:#845ef7">Deze ventilator is al gekoppeld aan deze behuizing.</code>, bij `VentilatorId`.

Lukt een controle niet, dan bewaar je niets: geen ventilator, geen koppeling, en geen regel in de historiek.

> [!IMPORTANT]
> Een <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/ventilator/vervang/<span style="color:#e64980"><b>{id}</b></span></code> die faalt, laat de oude ventilator staan. Kijk dus alles na voor je iets verwijdert of toevoegt.

> [!TIP]
> Gebruik `ExistsAsync` van je generieke repository, die je sinds 07_02 hebt.

---

### 5. Een koppeling terug, met de namen erbij

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/compatibiliteit</code> geeft na het bewaren niet langer de read-DTO van een compatibiliteit terug, maar de platte vorm uit punt 5 van 09_02:

```json
{
  "id": 7,
  "aantalPlaatsen": 4,
  "behuizingId": 1,
  "behuizingNaam": "Silent Base",
  "ventilatorId": 5,
  "ventilatorMerk": "Arctic"
}
```

De header `location` wijst nu naar <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">api/compatibiliteit/<span style="color:#e64980"><b>{id}</b></span>/details</code>, omdat die route dezelfde vorm teruggeeft.

> [!WARNING]
> Na `SaveChangesAsync` kent je nieuwe compatibiliteit haar Id, maar niet de naam van haar behuizing of het merk van haar ventilator: de navigation properties zijn leeg. Haal ze op zoals je details-endpoint dat doet, en map daarna.

---

### 6. Alles samen: een nieuwe ventilator, van formulier tot behuizing

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een nieuwe ventilator komt binnen, wordt gekoppeld, en een foute vervanging laat niets na. Zo komen alle stukken samen: je Data Annotations, je eigen controles die alle fouten tegelijk geven, de historiek die enkel echte wijzigingen bijhoudt, en de details uit 09_02.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk ventilator 2 bij met `{ "merk": "be quiet!", "afmetingInMm": 92, "verlichting": "geen", "prijs": 24.9 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `AfmetingInMm`: <code style="color:#845ef7">We verkopen enkel ventilatoren van 120 of 140 mm.</code>
2. Voeg deze ventilator toe. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met twee velden in `errors`: `Merk` en `Verlichting`. Bij `AfmetingInMm` staat niets: je methode is niet gestart. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/historiek</code> geeft `[]`.

   ```json
   { "merk": "", "afmetingInMm": 92, "verlichting": "RGB met 16,8 miljoen kleuren", "prijs": 9.99 }
   ```

3. Voeg deze ventilator toe. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met een ventilator met Id 5. De historiek bevat één regel: `toegevoegd`, met ventilatorId 5.

   ```json
   { "id": 99, "merk": "Arctic", "afmetingInMm": 120, "verlichting": "geen", "prijs": 9.99 }
   ```

4. Koppel met `{ "behuizingId": 9, "ventilatorId": 99, "aantalPlaatsen": 4 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met twee velden in `errors`: bij `BehuizingId` <code style="color:#845ef7">We vonden geen behuizing met Id 9.</code> en bij `VentilatorId` <code style="color:#845ef7">We vonden geen ventilator met Id 99.</code> Geen <code style="color:#f03e3e;font-weight:600">500</code>.
5. Koppel met `{ "behuizingId": 9, "ventilatorId": 5, "aantalPlaatsen": 0 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met enkel `AantalPlaatsen` in `errors`.
6. Koppel met `{ "id": 50, "behuizingId": 1, "ventilatorId": 5, "aantalPlaatsen": 4 }`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met de JSON uit punt 5. De header `location` eindigt op `api/compatibiliteit/7/details`.
7. Koppel nog eens hetzelfde. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `VentilatorId`: <code style="color:#845ef7">Deze ventilator is al gekoppeld aan deze behuizing.</code>
8. Vervang ventilator 1 door `{ "merk": "Noctua", "afmetingInMm": 92, "verlichting": "geen", "prijs": 19.9 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/ventilator/1</code> geeft nog altijd de Noctua van 120 mm, en de historiek bevat nog altijd één regel.
9. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> api/behuizing/1/details</code> geeft `"totaalPlaatsen": 9` en drie ventilatoren.
10. Verwijder ventilator 2. Je krijgt <code style="color:#f08c00;font-weight:600">400</code> met <code style="color:#845ef7">Deze ventilator past nog in een behuizing.</code>, als één zin, zoals in 06_02.
