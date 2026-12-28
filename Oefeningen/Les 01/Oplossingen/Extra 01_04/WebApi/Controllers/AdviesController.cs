using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/bouwadvies")]
public class AdviesController : ControllerBase
{
    [HttpGet]
    public string GetOverzicht()
    {
        return "Adviespaneel Bit & Byte. Vraag advies op over je budget, je doel of je koeling.";
    }

    [HttpGet("budget/{bedrag}")]
    public string GetBudget(int bedrag)
    {
        return BudgetadviesVoor(bedrag);
    }

    private string BudgetadviesVoor(int bedrag)
    {
        if (bedrag < 600)
        {
            return "Met dit budget kies je best een tweedehandstoestel.";
        }
        else if (bedrag < 1200)
        {
            return "Met dit budget bouw je een degelijke kantoor-pc.";
        }
        else if (bedrag < 2500)
        {
            return "Met dit budget bouw je een volwaardige gaming-pc.";
        }
        else
        {
            return "Met dit budget kan je vrijwel alles bouwen.";
        }
    }

    private const string OnbekendDoel = "We kennen dit doel niet.";

    [HttpGet("doel/{doel}/{bedrag}")]
    public string GetDoel(string doel, int bedrag)
    {
        int minimum = MinimumVoor(doel);
        if (minimum == 0)
        {
            return OnbekendDoel;
        }

        return DoeladviesVoor(doel, minimum, bedrag);
    }

    // Geeft 0 terug voor een doel dat we niet kennen.
    private int MinimumVoor(string doel)
    {
        switch (doel)
        {
            case "kantoor":
                return 600;
            case "gaming":
                return 1200;
            case "montage":
                return 1500;
            default:
                return 0;
        }
    }

    private string DoeladviesVoor(string doel, int minimum, int bedrag)
    {
        if (bedrag < minimum)
        {
            int tekort = minimum - bedrag;
            return $"Voor een {doel}-pc reken je op minstens {minimum} euro. Je komt {tekort} euro te kort.";
        }

        return $"Een {doel}-pc is haalbaar binnen dit budget.";
    }

    private const string OnbekendeKoeling = "We kennen dit soort koeling niet.";

    [HttpGet("koeling/{tdp}/{koeling}")]
    public string GetKoeling(int tdp, string koeling)
    {
        return KoeladviesVoor(tdp, koeling);
    }

    private string KoeladviesVoor(int tdp, string koeling)
    {
        if (koeling == "lucht")
        {
            if (tdp <= 95)
            {
                return "Een gewone luchtkoeler volstaat.";
            }
            else if (tdp <= 150)
            {
                return "Kies een zware luchtkoeler.";
            }
            else
            {
                return "Luchtkoeling volstaat niet, ga voor waterkoeling.";
            }
        }
        else if (koeling == "water")
        {
            if (tdp <= 250)
            {
                return "Een waterkoeling van 240 mm volstaat.";
            }
            else
            {
                return "Kies een radiator van 360 mm of groter.";
            }
        }
        else
        {
            return OnbekendeKoeling;
        }
    }

    [HttpGet("volledig/{doel}/{bedrag}/{tdp}/{koeling}")]
    public string GetVolledig(string doel, int bedrag, int tdp, string koeling)
    {
        int minimum = MinimumVoor(doel);
        if (minimum == 0)
        {
            return OnbekendDoel;
        }

        string advies = $"{BudgetadviesVoor(bedrag)} {DoeladviesVoor(doel, minimum, bedrag)} {KoeladviesVoor(tdp, koeling)}";

        bool koelingBekend = koeling == "lucht" || koeling == "water";
        string aangeraden = AangeradenKoelingVoor(doel);

        if (koelingBekend && koeling != aangeraden)
        {
            advies += $" Voor een {doel}-pc raden we {aangeraden} aan.";
        }

        return advies;
    }

    // Wordt enkel opgeroepen voor een doel dat we kennen.
    private string AangeradenKoelingVoor(string doel)
    {
        if (doel == "montage")
        {
            return "water";
        }

        return "lucht";
    }
}
