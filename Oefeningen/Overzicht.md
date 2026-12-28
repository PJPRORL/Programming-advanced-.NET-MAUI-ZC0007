# Overzicht van de oefeningen

Per les zijn er oefeningen van mijn leerkracht en extra oefeningen. In totaal zijn het er 115. Elke oefening heeft een opgave en een volledig project als oplossing. De uitleg bij elke oplossing staat in [Boek 3](../Leerboek/CSharp%20-%20leerboek%20V16%20-%20Boek%203%20-%20Examens%20en%20oplossingen.pdf).

## Wat zit in welke map?

| Map | Wat erin staat |
|---|---|
| `Leerkracht` | De opgaven van mijn leerkracht |
| `Extra` | Extra opgaven, gemaakt door Claude (AI) |
| `Oplossingen` | Per oefening een volledig project, gemaakt en getest door Claude. In `Van mijn leerkracht` staat wat ik van school kreeg |
| `Mijn uitwerking` | Wat ik zelf maakte |

## Een oplossing openen

1. Start de database, vanuit deze map: `docker compose up -d`. Voor les 01 tot 03 heb ik er geen nodig. Draait er nog een andere container op poort 5432, dan stop ik die eerst.
2. Open het `.slnx`-bestand van de oplossing in Visual Studio.
3. Open de **Package Manager Console**, en voer uit: `Add-Migration Start`, en daarna `Update-Database`. De migraties zitten er met opzet niet bij.
4. Start met F5. Scalar opent vanzelf.

De oplossingen van de extra oefeningen bouwen op elkaar verder: 07_04 vertrekt van 06_04. Ze gebruiken dan ook **dezelfde database**. Ga ik van de ene naar de andere, dan voer ik eerst `Drop-Database` uit.

## Les 01 · Routes en antwoorden

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 1.1](Les%2001/Leerkracht/Leerkracht%201.1.md) | CampusController: vier GET-endpoints | ●○○ | [project](Les%2001/Oplossingen/Leerkracht%201.1) |
| [Extra 01_02](Les%2001/Extra/Extra%2001_02.md) | Informatie over onderdelen | ●○○ | [project](Les%2001/Oplossingen/Extra%2001_02) |
| [Extra 01_03](Les%2001/Extra/Extra%2001_03.md) | Passen onderdelen samen? | ●●○ | [project](Les%2001/Oplossingen/Extra%2001_03) |
| [Extra 01_04](Les%2001/Extra/Extra%2001_04.md) | Bouwadvies met een eigen route | ●●● | [project](Les%2001/Oplossingen/Extra%2001_04) |
| [Extra 01_05](Les%2001/Extra/Extra%2001_05.md) | Lenersinfo van de bibliotheek | ●○○ | [project](Les%2001/Oplossingen/Extra%2001_05) |
| [Extra 01_06](Les%2001/Extra/Extra%2001_06.md) | Openingsuren van het zwembad | ●●○ | [project](Les%2001/Oplossingen/Extra%2001_06) |
| [Extra 01_07](Les%2001/Extra/Extra%2001_07.md) | Een dag op het festival | ●●● | [project](Les%2001/Oplossingen/Extra%2001_07) |

## Les 02 · Een lijst en de vijf bewerkingen

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 2.1](Les%2002/Leerkracht/Leerkracht%202.1.md) | Boeken opvragen: een model en een lijst | ●○○ | [project](Les%2002/Oplossingen/Leerkracht%202.1) |
| [Leerkracht 2.2](Les%2002/Leerkracht/Leerkracht%202.2.md) | Boeken toevoegen met POST | ●○○ | [project](Les%2002/Oplossingen/Leerkracht%202.2) |
| [Leerkracht 2.3](Les%2002/Leerkracht/Leerkracht%202.3.md) | Bestellingen bijwerken en verwijderen | ●●○ | [project](Les%2002/Oplossingen/Leerkracht%202.3) |
| [Leerkracht 2.4](Les%2002/Leerkracht/Leerkracht%202.4.md) | Evenementen: de volledige CRUD | ●●○ | [project](Les%2002/Oplossingen/Leerkracht%202.4) |
| [Extra 02_01](Les%2002/Extra/Extra%2002_01.md) | Artikelen opvragen | ●○○ | [project](Les%2002/Oplossingen/Extra%2002_01) |
| [Extra 02_02](Les%2002/Extra/Extra%2002_02.md) | Ventilatoren: volledige CRUD | ●●○ | [project](Les%2002/Oplossingen/Extra%2002_02) |
| [Extra 02_03](Les%2002/Extra/Extra%2002_03.md) | Bestellijnen schrappen en herstellen | ●●● | [project](Les%2002/Oplossingen/Extra%2002_03) |
| [Extra 02_04](Les%2002/Extra/Extra%2002_04.md) | Dieren opvragen | ●○○ | [project](Les%2002/Oplossingen/Extra%2002_04) |
| [Extra 02_05](Les%2002/Extra/Extra%2002_05.md) | Fietsen: volledige CRUD | ●●○ | [project](Les%2002/Oplossingen/Extra%2002_05) |
| [Extra 02_06](Les%2002/Extra/Extra%2002_06.md) | Tickets en vrije plaatsen | ●●● | [project](Les%2002/Oplossingen/Extra%2002_06) |

## Les 03 · Repository en dependency injection

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 3.1](Les%2003/Leerkracht/Leerkracht%203.1.md) | Boeken achter een repository | ●○○ | [project](Les%2003/Oplossingen/Leerkracht%203.1) |
| [Leerkracht 3.2](Les%2003/Leerkracht/Leerkracht%203.2.md) | Bestellingen: CRUD via een repository, met logging | ●●○ | [project](Les%2003/Oplossingen/Leerkracht%203.2) |
| [Leerkracht 3.3](Les%2003/Leerkracht/Leerkracht%203.3.md) | Films zoeken op genre | ●●○ | [project](Les%2003/Oplossingen/Leerkracht%203.3) |
| [Leerkracht 3.4](Les%2003/Leerkracht/Leerkracht%203.4.md) | Evenementen: alles van les 03 samen | ●●● | [project](Les%2003/Oplossingen/Leerkracht%203.4) |
| [Extra 03_01](Les%2003/Extra/Extra%2003_01.md) | Artikelen: van lijst naar repository | ●○○ | [project](Les%2003/Oplossingen/Extra%2003_01) |
| [Extra 03_02](Les%2003/Extra/Extra%2003_02.md) | Ventilatoren: CRUD en een historiek | ●●○ | [project](Les%2003/Oplossingen/Extra%2003_02) |
| [Extra 03_03](Les%2003/Extra/Extra%2003_03.md) | Bestellijnen: geheugen of bestand | ●●● | [project](Les%2003/Oplossingen/Extra%2003_03) |
| [Extra 03_04](Les%2003/Extra/Extra%2003_04.md) | Dieren: van lijst naar repository | ●○○ | [project](Les%2003/Oplossingen/Extra%2003_04) |
| [Extra 03_05](Les%2003/Extra/Extra%2003_05.md) | Fietsen: verhuren en terugbrengen | ●●○ | [project](Les%2003/Oplossingen/Extra%2003_05) |
| [Extra 03_06](Les%2003/Extra/Extra%2003_06.md) | Tickets: geheugen of bestand | ●●● | [project](Les%2003/Oplossingen/Extra%2003_06) |

## Les 04 · Naar de database

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 4.1](Les%2004/Leerkracht/Leerkracht%204.1.md) | Je eerste DbContext en je eerste migratie | ●○○ | [project](Les%2004/Oplossingen/Leerkracht%204.1) |
| [Leerkracht 4.2](Les%2004/Leerkracht/Leerkracht%204.2.md) | Bestellingen: CRUD op de database | ●●○ | [project](Les%2004/Oplossingen/Leerkracht%204.2) |
| [Leerkracht 4.3](Les%2004/Leerkracht/Leerkracht%204.3.md) | Films filteren in de database | ●●○ | [project](Les%2004/Oplossingen/Leerkracht%204.3) |
| [Leerkracht 4.4](Les%2004/Leerkracht/Leerkracht%204.4.md) | Evenementen: alles van les 04 samen | ●●● | [project](Les%2004/Oplossingen/Leerkracht%204.4) |
| [Extra 04_01](Les%2004/Extra/Extra%2004_01.md) | Artikelen in een database, en een kolom erbij | ●○○ | [project](Les%2004/Oplossingen/Extra%2004_01) |
| [Extra 04_02](Les%2004/Extra/Extra%2004_02.md) | Ventilatoren: twee tabellen, één context | ●●○ | [project](Les%2004/Oplossingen/Extra%2004_02) |
| [Extra 04_03](Les%2004/Extra/Extra%2004_03.md) | Bestellijnen op de database, en een migratie terugdraaien | ●●● | [project](Les%2004/Oplossingen/Extra%2004_03) |
| [Extra 04_04](Les%2004/Extra/Extra%2004_04.md) | Dieren in een database, in de stijl van je leerkracht | ●○○ | [project](Les%2004/Oplossingen/Extra%2004_04) |
| [Extra 04_05](Les%2004/Extra/Extra%2004_05.md) | Fietsverhuur: twee tabellen, zelf het Id berekenen | ●●○ | [project](Les%2004/Oplossingen/Extra%2004_05) |
| [Extra 04_06](Les%2004/Extra/Extra%2004_06.md) | Tickets op de database, en een migratie terugdraaien | ●●● | [project](Les%2004/Oplossingen/Extra%2004_06) |
| [Extra 04_07](Les%2004/Extra/Extra%2004_07.md) | De herstelplaats: een volledige API, in examenstijl | ●●○ | [project](Les%2004/Oplossingen/Extra%2004_07) |

## Les 05 · Asynchroon, met een repository

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 5.1](Les%2005/Leerkracht/Leerkracht%205.1.md) | Je eerste asynchrone repository | ●○○ | [project](Les%2005/Oplossingen/Leerkracht%205.1) |
| [Leerkracht 5.2](Les%2005/Leerkracht/Leerkracht%205.2.md) | Zoeken, sorteren en tellen | ●●○ | [project](Les%2005/Oplossingen/Leerkracht%205.2) |
| [Leerkracht 5.3](Les%2005/Leerkracht/Leerkracht%205.3.md) | Unieke waarden, gemiddelde, laagste en hoogste | ●●○ | [project](Les%2005/Oplossingen/Leerkracht%205.3) |
| [Leerkracht 5.4](Les%2005/Leerkracht/Leerkracht%205.4.md) | Bestellingen: repository, controller en rapporten | ●●● | [project](Les%2005/Oplossingen/Leerkracht%205.4) |
| [Extra 05_01](Les%2005/Extra/Extra%2005_01.md) | Artikelen: een asynchrone repository | ●○○ | [project](Les%2005/Oplossingen/Extra%2005_01) |
| [Extra 05_02](Les%2005/Extra/Extra%2005_02.md) | Ventilatoren: twee repositories, en cijfers uit de database | ●●○ | [project](Les%2005/Oplossingen/Extra%2005_02) |
| [Extra 05_03](Les%2005/Extra/Extra%2005_03.md) | Bestellijnen: bestand of database, allebei asynchroon | ●●● | [project](Les%2005/Oplossingen/Extra%2005_03) |
| [Extra 05_04](Les%2005/Extra/Extra%2005_04.md) | Dieren: dertien methodes in één repository | ●○○ | [project](Les%2005/Oplossingen/Extra%2005_04) |
| [Extra 05_05](Les%2005/Extra/Extra%2005_05.md) | Fietsverhuur: repositories die een lege tabel overleven | ●●○ | [project](Les%2005/Oplossingen/Extra%2005_05) |
| [Extra 05_06](Les%2005/Extra/Extra%2005_06.md) | Tickets: bestand of database, allebei asynchroon | ●●● | [project](Les%2005/Oplossingen/Extra%2005_06) |
| [Extra 05_07](Les%2005/Extra/Extra%2005_07.md) | De herstelplaats: zestien methodes, in examenstijl | ●●○ | [project](Les%2005/Oplossingen/Extra%2005_07) |

## Les 06 · Relaties

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 6.1](Les%2006/Leerkracht/Leerkracht%206.1.md) | Klanten en bestellingen: één op veel | ●○○ | [project](Les%2006/Oplossingen/Leerkracht%206.1) |
| [Leerkracht 6.2](Les%2006/Leerkracht/Leerkracht%206.2.md) | Klanten, bestellingen en producten met startgegevens | ●●○ | [project](Les%2006/Oplossingen/Leerkracht%206.2) |
| [Leerkracht 6.3](Les%2006/Leerkracht/Leerkracht%206.3.md) | Producten in bestellingen: veel op veel | ●●○ | [project](Les%2006/Oplossingen/Leerkracht%206.3) |
| [Leerkracht 6.4](Les%2006/Leerkracht/Leerkracht%206.4.md) | De webshop: alles van les 01 tot 06 | ●●● | [project](Les%2006/Oplossingen/Leerkracht%206.4) |
| [Extra 06_01](Les%2006/Extra/Extra%2006_01.md) | Leveranciers en artikelen: één op veel | ●○○ | [project](Les%2006/Oplossingen/Extra%2006_01) |
| [Extra 06_02](Les%2006/Extra/Extra%2006_02.md) | Ventilatoren in behuizingen: veel op veel | ●●○ | [project](Les%2006/Oplossingen/Extra%2006_02) |
| [Extra 06_03](Les%2006/Extra/Extra%2006_03.md) | Bestellingen met hun lijnen | ●●● | [project](Les%2006/Oplossingen/Extra%2006_03) |
| [Extra 06_04](Les%2006/Extra/Extra%2006_04.md) | Het asiel krijgt verblijven | ●○○ | [project](Les%2006/Oplossingen/Extra%2006_04) |
| [Extra 06_05](Les%2006/Extra/Extra%2006_05.md) | Fietsen met accessoires | ●●○ | [project](Les%2006/Oplossingen/Extra%2006_05) |
| [Extra 06_06](Les%2006/Extra/Extra%2006_06.md) | Tickets per concert | ●●● | [project](Les%2006/Oplossingen/Extra%2006_06) |
| [Extra 06_07](Les%2006/Extra/Extra%2006_07.md) | De herstelplaats krijgt vier tabellen | ●●● | [project](Les%2006/Oplossingen/Extra%2006_07) |

## Les 07 · Generieke repository en Unit of Work

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 7.1](Les%2007/Leerkracht/Leerkracht%207.1.md) | Fietscatalogus: één repository voor elke tabel | ●●○ | [project](Les%2007/Oplossingen/Leerkracht%207.1) |
| [Leerkracht 7.2](Les%2007/Leerkracht/Leerkracht%207.2.md) | Laptopcatalogus: erven, en enkel toevoegen wat ontbreekt | ●●○ | [project](Les%2007/Oplossingen/Leerkracht%207.2) |
| [Leerkracht 7.3](Les%2007/Leerkracht/Leerkracht%207.3.md) | ElektroniX: de Unit of Work | ●●○ | [project](Les%2007/Oplossingen/Leerkracht%207.3) |
| [Leerkracht 7.4](Les%2007/Leerkracht/Leerkracht%207.4.md) | ElektroniX: een bestelling met haar lijnen in één keer | ●●● | [project](Les%2007/Oplossingen/Leerkracht%207.4) |
| [Extra 07_01](Les%2007/Extra/Extra%2007_01.md) | Artikels en leveranciers via de Unit of Work | ●○○ | [project](Les%2007/Oplossingen/Extra%2007_01) |
| [Extra 07_02](Les%2007/Extra/Extra%2007_02.md) | Ventilatoren: twee tabellen, één keer bewaren | ●●○ | [project](Les%2007/Oplossingen/Extra%2007_02) |
| [Extra 07_03](Les%2007/Extra/Extra%2007_03.md) | Een bestelling in één keer plaatsen | ●●● | [project](Les%2007/Oplossingen/Extra%2007_03) |
| [Extra 07_04](Les%2007/Extra/Extra%2007_04.md) | Een dier verhuizen naar een ander verblijf | ●○○ | [project](Les%2007/Oplossingen/Extra%2007_04) |
| [Extra 07_05](Les%2007/Extra/Extra%2007_05.md) | Een accessoire uit het assortiment halen | ●●○ | [project](Les%2007/Oplossingen/Extra%2007_05) |
| [Extra 07_06](Les%2007/Extra/Extra%2007_06.md) | Een groep tickets in één keer verkopen | ●●● | [project](Les%2007/Oplossingen/Extra%2007_06) |
| [Extra 07_07](Les%2007/Extra/Extra%2007_07.md) | Een herstelling met haar onderdelen | ●●● | [project](Les%2007/Oplossingen/Extra%2007_07) |

## Les 08 · Gegevens meeladen

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 8.1](Les%2008/Leerkracht/Leerkracht%208.1.md) | Een bestelling met haar klant | ●○○ | [project](Les%2008/Oplossingen/Leerkracht%208.1) |
| [Leerkracht 8.2](Les%2008/Leerkracht/Leerkracht%208.2.md) | Een bestelling met alles erop en eraan | ●●○ | [project](Les%2008/Oplossingen/Leerkracht%208.2) |
| [Leerkracht 8.3](Les%2008/Leerkracht/Leerkracht%208.3.md) | Een klant met al haar bestellingen | ●●○ | [project](Les%2008/Oplossingen/Leerkracht%208.3) |
| [Leerkracht 8.4](Les%2008/Leerkracht/Leerkracht%208.4.md) | ElektroniX: acht endpoints met Include | ●●● | [project](Les%2008/Oplossingen/Leerkracht%208.4) |
| [Extra 08_01](Les%2008/Extra/Extra%2008_01.md) | Leveranciers met hun artikelen | ●○○ | [project](Les%2008/Oplossingen/Extra%2008_01) |
| [Extra 08_02](Les%2008/Extra/Extra%2008_02.md) | Behuizingen en ventilatoren, van alle kanten | ●●○ | [project](Les%2008/Oplossingen/Extra%2008_02) |
| [Extra 08_03](Les%2008/Extra/Extra%2008_03.md) | Alle bestellingen van één klant | ●●● | [project](Les%2008/Oplossingen/Extra%2008_03) |
| [Extra 08_04](Les%2008/Extra/Extra%2008_04.md) | Alle verblijven met hun dieren | ●○○ | [project](Les%2008/Oplossingen/Extra%2008_04) |
| [Extra 08_05](Les%2008/Extra/Extra%2008_05.md) | Een fiets met haar uitrusting | ●●○ | [project](Les%2008/Oplossingen/Extra%2008_05) |
| [Extra 08_06](Les%2008/Extra/Extra%2008_06.md) | Concerten van één jaar, met hun tickets | ●●● | [project](Les%2008/Oplossingen/Extra%2008_06) |
| [Extra 08_07](Les%2008/Extra/Extra%2008_07.md) | De werkbon van een technieker | ●●● | [project](Les%2008/Oplossingen/Extra%2008_07) |

## Les 09 · DTO’s en Mapster

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 9.1](Les%2009/Leerkracht/Leerkracht%209.1.md) | Boeken zonder interne notities | ●○○ | [project](Les%2009/Oplossingen/Leerkracht%209.1) |
| [Leerkracht 9.2](Les%2009/Leerkracht/Leerkracht%209.2.md) | Activiteiten: wat de client niet mag kiezen | ●●○ | [project](Les%2009/Oplossingen/Leerkracht%209.2) |
| [Leerkracht 9.3](Les%2009/Leerkracht/Leerkracht%209.3.md) | Een reservatie met berekende totalen | ●●● | [project](Les%2009/Oplossingen/Leerkracht%209.3) |
| [Leerkracht 9.4](Les%2009/Leerkracht/Leerkracht%209.4.md) | Inschrijven voor een cursus | ●●● | [project](Les%2009/Oplossingen/Leerkracht%209.4) |
| [Extra 09_01](Les%2009/Extra/Extra%2009_01.md) | Artikels en leveranciers met DTO's | ●○○ | [project](Les%2009/Oplossingen/Extra%2009_01) |
| [Extra 09_02](Les%2009/Extra/Extra%2009_02.md) | Een behuizing zoals de balie ze wil zien | ●●○ | [project](Les%2009/Oplossingen/Extra%2009_02) |
| [Extra 09_03](Les%2009/Extra/Extra%2009_03.md) | Eén overzicht per klant | ●●● | [project](Les%2009/Oplossingen/Extra%2009_03) |
| [Extra 09_04](Les%2009/Extra/Extra%2009_04.md) | Het asiel met DTO's | ●○○ | [project](Les%2009/Oplossingen/Extra%2009_04) |
| [Extra 09_05](Les%2009/Extra/Extra%2009_05.md) | De fietsverhuur met DTO's | ●●○ | [project](Les%2009/Oplossingen/Extra%2009_05) |
| [Extra 09_06](Les%2009/Extra/Extra%2009_06.md) | Eén overzicht per jaar | ●●● | [project](Les%2009/Oplossingen/Extra%2009_06) |
| [Extra 09_07](Les%2009/Extra/Extra%2009_07.md) | De werkbon, plat en met totalen | ●●● | [project](Les%2009/Oplossingen/Extra%2009_07) |

## Les 10 · Validatie

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 10.1](Les%2010/Leerkracht/Leerkracht%2010.1.md) | Tentoonstellingen: regels op de write-DTO | ●○○ | [project](Les%2010/Oplossingen/Leerkracht%2010.1) |
| [Leerkracht 10.2](Les%2010/Leerkracht/Leerkracht%2010.2.md) | Trainingsgroepen: een PUT met een write-DTO | ●●○ | [project](Les%2010/Oplossingen/Leerkracht%2010.2) |
| [Leerkracht 10.3](Les%2010/Leerkracht/Leerkracht%2010.3.md) | Uitleningen: een eigen controle in ModelState | ●●○ | [project](Les%2010/Oplossingen/Leerkracht%2010.3) |
| [Leerkracht 10.4](Les%2010/Leerkracht/Leerkracht%2010.4.md) | Reserveringen: eerst 404, dan 400 | ●●● | [project](Les%2010/Oplossingen/Leerkracht%2010.4) |
| [Extra 10_01](Les%2010/Extra/Extra%2010_01.md) | Een artikel van invoer tot overzicht | ●○○ | [project](Les%2010/Oplossingen/Extra%2010_01) |
| [Extra 10_02](Les%2010/Extra/Extra%2010_02.md) | Alle fouten tegelijk tonen | ●●○ | [project](Les%2010/Oplossingen/Extra%2010_02) |
| [Extra 10_03](Les%2010/Extra/Extra%2010_03.md) | Een volledige bestelling, alles of niets | ●●● | [project](Les%2010/Oplossingen/Extra%2010_03) |
| [Extra 10_04](Les%2010/Extra/Extra%2010_04.md) | Een verblijf loopt vol | ●○○ | [project](Les%2010/Oplossingen/Extra%2010_04) |
| [Extra 10_05](Les%2010/Extra/Extra%2010_05.md) | Een nieuwe fiets uitrusten | ●●○ | [project](Les%2010/Oplossingen/Extra%2010_05) |
| [Extra 10_06](Les%2010/Extra/Extra%2010_06.md) | Eén stoel, één ticket | ●●● | [project](Les%2010/Oplossingen/Extra%2010_06) |
| [Extra 10_07](Les%2010/Extra/Extra%2010_07.md) | Een herstelling, van aanmelding tot onderdelen | ●●● | [project](Les%2010/Oplossingen/Extra%2010_07) |

## Les 11 · Unit tests en TDD

| Oefening | Wat ik maak | Niveau | Oplossing |
|---|---|---|---|
| [Leerkracht 11.1](Les%2011/Leerkracht/Leerkracht%2011.1.md) | Je eerste tests: de verhuurprijs | ●○○ | [project](Les%2011/Oplossingen/Leerkracht%2011.1) |
| [Leerkracht 11.2](Les%2011/Leerkracht/Leerkracht%2011.2.md) | Boetes: grenzen testen | ●●○ | [project](Les%2011/Oplossingen/Leerkracht%2011.2) |
| [Leerkracht 11.3](Les%2011/Leerkracht/Leerkracht%2011.3.md) | Een controller testen met een mock | ●●○ | [project](Les%2011/Oplossingen/Leerkracht%2011.3) |
| [Leerkracht 11.4](Les%2011/Leerkracht/Leerkracht%2011.4.md) | Inschrijvingen: eerst de test, dan de code | ●●● | [project](Les%2011/Oplossingen/Leerkracht%2011.4) |
| [Extra 11_01](Les%2011/Extra/Extra%2011_01.md) | Je eerste tests voor een controller | ●○○ | [project](Les%2011/Oplossingen/Extra%2011_01) |
| [Extra 11_02](Les%2011/Extra/Extra%2011_02.md) | Eén wijziging, één rode test | ●●○ | [project](Les%2011/Oplossingen/Extra%2011_02) |
| [Extra 11_03](Les%2011/Extra/Extra%2011_03.md) | Korting voor trouwe klanten: een service testen | ●●● | [project](Les%2011/Oplossingen/Extra%2011_03) |
| [Extra 11_04](Les%2011/Extra/Extra%2011_04.md) | Een vol verblijf testen | ●○○ | [project](Les%2011/Oplossingen/Extra%2011_04) |
| [Extra 11_05](Les%2011/Extra/Extra%2011_05.md) | Testgegevens die een fout zichtbaar maken | ●●○ | [project](Les%2011/Oplossingen/Extra%2011_05) |
| [Extra 11_06](Les%2011/Extra/Extra%2011_06.md) | Vrije plaatsen: de regels vastleggen | ●●● | [project](Les%2011/Oplossingen/Extra%2011_06) |
| [Extra 11_07](Les%2011/Extra/Extra%2011_07.md) | Elke regel een test | ●●○ | [project](Les%2011/Oplossingen/Extra%2011_07) |
