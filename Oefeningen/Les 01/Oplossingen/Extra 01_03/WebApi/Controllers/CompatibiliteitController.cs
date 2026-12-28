using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CompatibiliteitController : ControllerBase
{
    [HttpGet]
    public string GetBericht()
    {
        return "Compatibiliteitsbalie Bit & Byte. Geef twee onderdelen op om ze te vergelijken.";
    }

    [HttpGet("socket/{socketProcessor}/{socketMoederbord}")]
    public string GetSocket(string socketProcessor, string socketMoederbord)
    {
        return SocketoordeelVoor(socketProcessor, socketMoederbord);
    }

    private string SocketoordeelVoor(string socketProcessor, string socketMoederbord)
    {
        if (socketProcessor.Equals(socketMoederbord, StringComparison.OrdinalIgnoreCase))
        {
            return "De processor past op dit moederbord.";
        }

        return $"De processor past niet: {socketProcessor} tegenover {socketMoederbord}.";
    }

    [HttpGet("voeding/{wattage}/{verbruik}")]
    public string GetVoeding(int wattage, int verbruik)
    {
        return VoedingsadviesVoor(wattage, verbruik);
    }

    private string VoedingsadviesVoor(int wattage, int verbruik)
    {
        int marge = wattage - verbruik;

        if (marge < 0)
        {
            return "De voeding is te zwak voor deze build.";
        }
        else if (marge < 100)
        {
            return "De voeding volstaat, maar de marge is krap.";
        }
        else
        {
            return "De voeding is ruim voldoende.";
        }
    }

    [HttpGet("sloten/{aantalSloten}/{aantalModules}")]
    public string GetSloten(int aantalSloten, int aantalModules)
    {
        return SlotenberichtVoor(aantalSloten, aantalModules);
    }

    private string SlotenberichtVoor(int aantalSloten, int aantalModules)
    {
        if (aantalModules > aantalSloten)
        {
            return $"Er passen maar {aantalSloten} modules in dit moederbord.";
        }
        else if (aantalModules == aantalSloten)
        {
            return "Alle sloten worden gebruikt.";
        }
        else
        {
            int vrij = aantalSloten - aantalModules;
            return $"Er blijven nog {vrij} sloten vrij.";
        }
    }

    [HttpGet("build/{build}/{socketProcessor}/{wattage}/{aantalModules}")]
    public string GetBuild(string build, string socketProcessor, int wattage, int aantalModules)
    {
        string socketMoederbord;
        int aantalSloten;
        int verbruik;

        switch (build)
        {
            case "kantoor":
                socketMoederbord = "AM5";
                aantalSloten = 2;
                verbruik = 180;
                break;
            case "gaming":
                socketMoederbord = "AM5";
                aantalSloten = 4;
                verbruik = 520;
                break;
            case "montage":
                socketMoederbord = "LGA1700";
                aantalSloten = 4;
                verbruik = 610;
                break;
            default:
                return "We kennen deze build niet.";
        }

        string socket = SocketoordeelVoor(socketProcessor, socketMoederbord);
        string voeding = VoedingsadviesVoor(wattage, verbruik);
        string sloten = SlotenberichtVoor(aantalSloten, aantalModules);

        return $"{socket} {voeding} {sloten}";
    }
}
