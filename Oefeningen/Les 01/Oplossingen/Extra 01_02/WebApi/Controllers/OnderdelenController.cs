using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class OnderdelenController : ControllerBase
{
    [HttpGet]
    public string GetOpeningsbericht()
    {
        return "Welkom bij de onderdelenbalie van Bit & Byte.";
    }

    private const string OnbekendeSoort = "Sorry, dit soort onderdeel verkopen wij niet.";

    [HttpGet("soort/{soort}")]
    public string GetUitleg(string soort)
    {
        return UitlegVoor(soort);
    }

    private string UitlegVoor(string soort)
    {
        switch (soort)
        {
            case "moederbord":
                return "Het moederbord verbindt alle onderdelen met elkaar.";
            case "processor":
                return "De processor voert alle berekeningen uit.";
            case "videokaart":
                return "De videokaart tekent het beeld voor je scherm.";
            default:
                return OnbekendeSoort;
        }
    }

    [HttpGet("voorraad/{aantal}")]
    public string GetVoorraad(int aantal)
    {
        return VoorraadstatusVoor(aantal);
    }

    private string VoorraadstatusVoor(int aantal)
    {
        if (aantal <= 0)
        {
            return "Niet op voorraad, bestel bij de leverancier.";
        }
        else if (aantal <= 4)
        {
            return "Beperkt op voorraad, hou dit in het oog.";
        }
        else
        {
            return "Ruim op voorraad.";
        }
    }

    [HttpGet("code/{artikelcode}")]
    public string GetCode(string artikelcode)
    {
        return CodeberichtVoor(artikelcode);
    }

    private string CodeberichtVoor(string artikelcode)
    {
        return $"Artikelcode {artikelcode.ToUpper()} telt {artikelcode.Length} tekens.";
    }

    [HttpGet("fiche/{soort}")]
    public string GetFiche(string soort)
    {
        string artikelcode;
        int voorraad;

        switch (soort)
        {
            case "moederbord":
                artikelcode = "MB-B650-01";
                voorraad = 12;
                break;
            case "processor":
                artikelcode = "CPU-7600X-01";
                voorraad = 3;
                break;
            case "videokaart":
                artikelcode = "GPU-4070-01";
                voorraad = 0;
                break;
            default:
                return OnbekendeSoort;
        }

        return $"{UitlegVoor(soort)} {VoorraadstatusVoor(voorraad)} {CodeberichtVoor(artikelcode)}";
    }
}
