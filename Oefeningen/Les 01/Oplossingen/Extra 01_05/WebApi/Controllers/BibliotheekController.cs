using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class BibliotheekController : ControllerBase
{
    [HttpGet]
    public string GetWelkom()
    {
        return "Welkom in De Leeszaal. Wij zijn open van dinsdag tot zaterdag.";
    }

    [HttpGet("afdeling/{afdeling}")]
    public string GetAfdeling(string afdeling)
    {
        return AfdelingsinfoVoor(afdeling);
    }

    private string AfdelingsinfoVoor(string afdeling)
    {
        switch (afdeling)
        {
            case "jeugd":
                return "De jeugdafdeling vind je op het gelijkvloers, achteraan links.";
            case "strips":
                return "De stripafdeling vind je op de eerste verdieping.";
            case "studie":
                return "De studiezaal vind je op de tweede verdieping en is stiltezone.";
            default:
                return "Sorry, deze afdeling bestaat niet in onze bibliotheek.";
        }
    }

    [HttpGet("boete/{dagen}")]
    public string GetBoete(int dagen)
    {
        return BoeteberichtVoor(dagen);
    }

    private string BoeteberichtVoor(int dagen)
    {
        if (dagen <= 0)
        {
            return "Je bent op tijd, er is geen boete.";
        }
        else if (dagen <= 7)
        {
            return "Je betaalt een boete van 1 euro.";
        }
        else
        {
            return "Je betaalt een boete van 5 euro en je lidkaart wordt geblokkeerd.";
        }
    }

    [HttpGet("lidkaart/{nummer}")]
    public string GetLidkaart(string nummer)
    {
        return LidkaartberichtVoor(nummer);
    }

    private string LidkaartberichtVoor(string nummer)
    {
        string controlecode = nummer.Substring(nummer.Length - 4);
        return $"Lidkaart {nummer} heeft controlecode {controlecode}.";
    }

    [HttpGet("lener/{nummer}")]
    public string GetLener(string nummer)
    {
        string afdeling;
        int dagenTeLaat;

        switch (nummer)
        {
            case "LZ-2026-4471":
                afdeling = "jeugd";
                dagenTeLaat = 0;
                break;
            case "LZ-2026-8820":
                afdeling = "strips";
                dagenTeLaat = 4;
                break;
            case "LZ-2025-1093":
                afdeling = "studie";
                dagenTeLaat = 19;
                break;
            default:
                return "We kennen dit lidkaartnummer niet.";
        }

        return $"{LidkaartberichtVoor(nummer)} {AfdelingsinfoVoor(afdeling)} {BoeteberichtVoor(dagenTeLaat)}";
    }
}
