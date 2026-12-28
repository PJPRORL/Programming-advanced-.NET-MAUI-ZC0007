using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/festival")]
public class PodiumController : ControllerBase
{
    [HttpGet]
    public string GetOverzicht()
    {
        return "Welkom op Klankdal. Drie podia, twee dagen, één weide.";
    }

    [HttpGet("podium/{podium}/{uur}")]
    public string GetPodium(string podium, int uur)
    {
        return PodiumberichtVoor(podium, uur);
    }

    private string PodiumberichtVoor(string podium, int uur)
    {
        if (podium == "hoofdpodium")
        {
            if (uur < 18)
            {
                return "Op het hoofdpodium spelen nu de opwarmers.";
            }
            else if (uur <= 21)
            {
                return "Op het hoofdpodium speelt nu de hoofdact.";
            }
            else
            {
                return "Het hoofdpodium is gesloten.";
            }
        }
        else if (podium == "tent")
        {
            if (uur < 22)
            {
                return "In de tent draaien de dj's van de dag.";
            }
            else
            {
                return "In de tent begint nu de nachtset.";
            }
        }
        else if (podium == "strand")
        {
            return "Op het strandpodium speelt akoestische muziek.";
        }
        else
        {
            return "Dit podium staat niet op het terrein.";
        }
    }

    private const string OnbekendType = "Dit tickettype bestaat niet.";

    [HttpGet("ticket/{type}/{leeftijd}")]
    public string GetTicket(string type, int leeftijd)
    {
        return TicketberichtVoor(type, leeftijd);
    }

    private string TicketberichtVoor(string type, int leeftijd)
    {
        decimal basisprijs;
        switch (type)
        {
            case "dag":
                basisprijs = 65;
                break;
            case "combi":
                basisprijs = 120;
                break;
            case "vip":
                basisprijs = 210;
                break;
            default:
                return OnbekendType;
        }

        if (leeftijd < 12)
        {
            return "Kinderen jonger dan 12 komen gratis binnen.";
        }

        decimal prijs = basisprijs;
        if (leeftijd <= 17)
        {
            prijs = basisprijs / 2;
        }

        return $"Een {type}ticket kost jou {prijs} euro.";
    }

    [HttpGet("weer/{graden}/{regenkans}")]
    public string GetWeer(int graden, int regenkans)
    {
        return WeeradviesVoor(graden, regenkans);
    }

    private string WeeradviesVoor(int graden, int regenkans)
    {
        if (regenkans > 70)
        {
            return "Neem een regenjas mee.";
        }
        else if (graden > 28)
        {
            return "Neem water en zonnecrème mee.";
        }
        else if (graden < 12)
        {
            return "Trek een warme trui aan.";
        }
        else
        {
            return "Ideaal festivalweer.";
        }
    }

    [HttpGet("plan/{type}/{leeftijd}/{podium}/{uur}")]
    public string GetPlan(string type, int leeftijd, string podium, int uur)
    {
        string ticket = TicketberichtVoor(type, leeftijd);
        if (ticket == OnbekendType)
        {
            return OnbekendType;
        }

        int graden;
        int regenkans;

        if (uur < 12)
        {
            graden = 14;
            regenkans = 20;
        }
        else if (uur <= 17)
        {
            graden = 29;
            regenkans = 10;
        }
        else if (uur <= 21)
        {
            graden = 22;
            regenkans = 80;
        }
        else
        {
            graden = 11;
            regenkans = 30;
        }

        return $"{ticket} {PodiumberichtVoor(podium, uur)} {WeeradviesVoor(graden, regenkans)}";
    }
}
