# 10_05

<b>Hoofdstuk 10</b> &nbsp;·&nbsp; Write-DTO's, Data Annotations en eigen controles &nbsp;·&nbsp; Fietsverhuur &nbsp;·&nbsp; niveau <span style="color:#f08c00">●●○</span> &nbsp;·&nbsp; ±2,5 uur

## Leerdoel

Na deze oefening kan je Data Annotations en eigen controles samen gebruiken: de annotaties voor wat in de body zelf staat, je eigen controles voor wat afhangt van de gegevens in je database.

Je leert alle fouten van één verzoek tegelijk teruggeven, een regel nakijken die afhangt van de toestand van een fiets, en een write-DTO na het bewaren teruggeven als een read-DTO met de namen erbij.

Daarnaast merk je dat de regels uit 02_05 voor een fiets volledig in Data Annotations passen, en dat je controller daardoor korter wordt.

## 

## Opdracht

De balie vult fietsen en uitrusting in via een formulier. Vandaag krijgt ze bij een fout één zin terug, en bij een fiets die niet bestaat zelfs een <code style="color:#f03e3e;font-weight:600">500</code>. Ze wil alle fouten tegelijk zien, elk bij haar veld. En een fiets die op pad is, mag geen uitrusting bijkrijgen.

Jouw taak is om de write-DTO's uit 09_05 te laten nakijken met Data Annotations, de regels die je database nodig hebben in eigen controles te zetten, en een nieuwe koppeling meteen met de namen terug te geven.

Via de API moet de balie, net als in 09_05, fietsen kunnen beheren, vervangen, verhuren en terugbrengen, accessoires koppelen en uit het assortiment halen, de verhuringen nalezen en de details tonen. Daarnaast moet ze:

1. bij een fout in een formulier alle fouten tegelijk zien, elk bij haar veld;
2. na een nieuwe koppeling meteen het type van de fiets en de naam van het accessoire zien.

Implementeer onderstaande functionaliteiten.

### 1. Je vertrekpunt

Vertrek van je eigen oplossing van 09_05. Alle endpoints blijven werken, met dezelfde routes. Je modellen en je database veranderen niet. De startgegevens blijven die van 06_05.

Vanaf deze oefening geeft elk endpoint met een write-DTO een <code style="color:#f08c00;font-weight:600">400</code> in de vorm van les 10: een lijst fouten per veld, in `errors`, met `ValidationProblem()`. In de testscenario's staat enkel wat er in `errors` hoort. Een <code style="color:#f08c00;font-weight:600">404</code> blijft zonder body. Endpoints zonder write-DTO, zoals <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsen/verhuur/<span style="color:#e64980"><b>{id}</b></span></code>, houden hun <code style="color:#f08c00;font-weight:600">400</code> met één zin.

---

### 2. De write-DTO van een fiets

De drie regels uit 02_05 en de lengte uit 04_05 worden Data Annotations op de write-DTO van een fiets. Ze gelden voor <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsen</code>, <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsen/<span style="color:#e64980"><b>{id}</b></span></code> en <span style="background:#d9822b;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>PUT</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsen/vervang/<span style="color:#e64980"><b>{id}</b></span></code>.

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `type` | verplicht, niet leeg | <code style="color:#845ef7">Een fiets moet een type hebben.</code> |
| `type` | hoogstens 30 tekens | <code style="color:#845ef7">Het type mag hoogstens 30 tekens lang zijn.</code> |
| `framemaat` | van 44 tot en met 62 | <code style="color:#845ef7">De framemaat moet tussen 44 en 62 liggen.</code> |
| `prijsPerDag` | van 0,01 tot en met 100 | <code style="color:#845ef7">De prijs per dag moet groter zijn dan 0.</code> |

Haal daarna de `if`'s voor deze regels weg uit je controller. Een fiets heeft geen eigen controle meer nodig.

> [!NOTE]
> Bij een vervanging keek je in 03_05 eerst of de oude fiets bestaat, en pas daarna naar de nieuwe. Met Data Annotations kan dat niet meer: ze lopen voor je methode start. Een vervanging van fiets 99 met een framemaat van 70 geeft nu <code style="color:#f08c00;font-weight:600">400</code>, geen <code style="color:#f08c00;font-weight:600">404</code>. Wil je toch eerst de <code style="color:#f08c00;font-weight:600">404</code>, kijk dan naar 10_06.

---

### 3. De write-DTO van een koppeling

Zet op de write-DTO van <span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsaccessoires</code> deze regels:

| Veld | Regel | Tekst bij een fout |
|------|-------|--------------------|
| `fietsId` | minstens 1 | <code style="color:#845ef7">Kies een fiets.</code> |
| `accessoireId` | minstens 1 | <code style="color:#845ef7">Kies een accessoire.</code> |
| `aantal` | van 1 tot en met 5 | <code style="color:#845ef7">Een fiets krijgt 1 tot 5 stuks van een accessoire.</code> |

---

### 4. Eigen controles, allemaal tegelijk

Schrijf in de controller van de koppelingen een private methode die alle eigen controles doet, en elke fout met `ModelState.AddModelError()` bij haar veld zet. Stop niet bij de eerste fout: de balie wil ze allemaal tegelijk zien.

- de fiets bestaat niet: <code style="color:#845ef7">We vonden geen fiets met Id <span style="color:#e64980"><b>{fietsId}</b></span>.</code>, bij `FietsId`;
- de fiets bestaat, maar is verhuurd: <code style="color:#845ef7">Een verhuurde fiets krijgt geen uitrusting bij.</code>, bij `FietsId`;
- het accessoire bestaat niet: <code style="color:#845ef7">We vonden geen accessoire met Id <span style="color:#e64980"><b>{accessoireId}</b></span>.</code>, bij `AccessoireId`;
- bestaan ze allebei, maar hoort dit accessoire al bij deze fiets: <code style="color:#845ef7">Dit accessoire hoort al bij deze fiets.</code>, bij `AccessoireId`.

Daarna geeft je endpoint `ValidationProblem(ModelState)` terug als `ModelState` niet geldig is, en bewaar je niets.

> [!TIP]
> Gebruik `ExistsAsync` van je generieke repository, die je sinds 07_05 hebt. Voor de regel over een verhuurde fiets heb je wel de fiets zelf nodig.

---

### 5. Een koppeling terug, met de namen erbij

<span style="background:#2f9e44;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>POST</b></span> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsaccessoires</code> geeft na het bewaren niet langer de read-DTO van een koppeling terug, maar de platte vorm uit punt 5 van 09_05:

```json
{
  "id": 7,
  "aantal": 1,
  "fietsId": 5,
  "fietsType": "stadsfiets",
  "accessoireId": 2,
  "accessoireNaam": "helm"
}
```

De header `location` wijst nu naar <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap">fietsaccessoires/<span style="color:#e64980"><b>{id}</b></span>/details</code>, omdat die route dezelfde vorm teruggeeft.

> [!WARNING]
> Na `SaveChangesAsync` kent je nieuwe koppeling haar Id, maar niet het type van haar fiets of de naam van haar accessoire: de navigation properties zijn leeg. Haal ze op zoals je details-endpoint dat doet, en map daarna.

---

### 6. Alles samen: een nieuwe fiets uitrusten

<span style="background:#7048e8;color:#fff;padding:1px 7px;border-radius:4px;font-size:90%"><b>SAMENGESTELDE OEFENING</b></span>

Een nieuwe fiets komt binnen, krijgt uitrusting, en zodra ze verhuurd is, krijgt ze er niets meer bij. Zo komen alle stukken samen: je Data Annotations, je eigen controles die alle fouten tegelijk geven, een regel over de beschikbaarheid, en de details uit 09_05.

#### Testscenario

Bouw je database opnieuw op, zodat ze exact de startgegevens bevat, en doorloop deze reeks:

1. Werk fiets 2 bij met `{ "type": "mountainbike", "framemaat": 70, "prijsPerDag": 18 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `Framemaat`: <code style="color:#845ef7">De framemaat moet tussen 44 en 62 liggen.</code>
2. Voeg een fiets toe met `{ "type": "", "framemaat": 70, "prijsPerDag": 0 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met drie velden in `errors`: `Type`, `Framemaat` en `PrijsPerDag`. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsen</code> geeft nog altijd vier fietsen.
3. Voeg deze fiets toe. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met een fiets met Id 5 die beschikbaar is.

   ```json
   { "id": 99, "type": "stadsfiets", "framemaat": 50, "prijsPerDag": 11, "isBeschikbaar": false }
   ```

4. Koppel met `{ "fietsId": 9, "accessoireId": 99, "aantal": 1 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met twee velden in `errors`: bij `FietsId` <code style="color:#845ef7">We vonden geen fiets met Id 9.</code> en bij `AccessoireId` <code style="color:#845ef7">We vonden geen accessoire met Id 99.</code> Geen <code style="color:#f03e3e;font-weight:600">500</code>.
5. Koppel met `{ "fietsId": 3, "accessoireId": 2, "aantal": 1 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `FietsId`: <code style="color:#845ef7">Een verhuurde fiets krijgt geen uitrusting bij.</code> Fiets 3 is de e-bike, en die is niet beschikbaar.
6. Koppel met `{ "fietsId": 9, "accessoireId": 2, "aantal": 0 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met enkel `Aantal` in `errors`: je methode is niet gestart.
7. Koppel met `{ "id": 50, "fietsId": 5, "accessoireId": 2, "aantal": 1 }`. Je krijgt <code style="color:#37b24d;font-weight:600">201</code>, met de JSON uit punt 5. De header `location` eindigt op `fietsaccessoires/7/details`.
8. Koppel nog eens hetzelfde. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `AccessoireId`: <code style="color:#845ef7">Dit accessoire hoort al bij deze fiets.</code>
9. Vervang fiets 1 door `{ "type": "stadsfiets", "framemaat": 70, "prijsPerDag": 13 }`. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>. <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsen/1/details</code> geeft nog altijd de accessoires 1 en 4.
10. Werk fiets 2 bij met `{ "type": "mountainbike", "framemaat": 50, "prijsPerDag": 19, "isBeschikbaar": false }`. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. Fiets 2 heeft framemaat 50, en is nog altijd beschikbaar.
11. Verhuur fiets 5. Je krijgt <code style="color:#37b24d;font-weight:600">204</code>. Koppel daarna accessoire 1 aan fiets 5, met aantal 1. Je krijgt <code style="color:#f08c00;font-weight:600">400</code>, met in `errors` bij `FietsId`: <code style="color:#845ef7">Een verhuurde fiets krijgt geen uitrusting bij.</code> <code style="color:#0c8599;background:rgba(34,184,207,.18);white-space:nowrap"><b>GET</b> fietsen/5/details</code> geeft nog altijd `"aantalStuks": 1`.
