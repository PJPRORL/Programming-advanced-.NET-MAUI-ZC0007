using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ZwembadController : ControllerBase
{
    [HttpGet]
    public string GetOpeningsuren()
    {
        return "Zwembad De Waterval is elke dag open van 7 tot 21 uur.";
    }

    private const string OnbekendeDag = "We kennen deze dag niet.";

    [HttpGet("tarief/{leeftijd}/{dag}")]
    public string GetTarief(int leeftijd, string dag)
    {
        return TariefVoor(leeftijd, dag);
    }

    private string TariefVoor(int leeftijd, string dag)
    {
        if (dag != "week" && dag != "weekend")
        {
            return OnbekendeDag;
        }

        if (leeftijd < 3)
        {
            return "Gratis.";
        }

        int prijs;
        if (leeftijd <= 17)
        {
            prijs = 2;
        }
        else if (leeftijd <= 64)
        {
            prijs = 4;
        }
        else
        {
            prijs = 3;
        }

        if (dag == "weekend")
        {
            prijs = prijs + 1;
        }

        return $"Je betaalt {prijs} euro.";
    }

    [HttpGet("temperatuur/{graden}")]
    public string GetTemperatuur(int graden)
    {
        return TemperatuurberichtVoor(graden);
    }

    private string TemperatuurberichtVoor(int graden)
    {
        if (graden < 24)
        {
            return "Het water is fris, neem je tijd om in te stappen.";
        }
        else if (graden <= 28)
        {
            return "Het water heeft een aangename temperatuur.";
        }
        else
        {
            return "Het water is warm, ideaal voor de kleinsten.";
        }
    }

    [HttpGet("banen/{aantalBanen}/{aantalZwemmers}")]
    public string GetBanen(int aantalBanen, int aantalZwemmers)
    {
        return DrukteberichtVoor(aantalBanen, aantalZwemmers);
    }

    private string DrukteberichtVoor(int aantalBanen, int aantalZwemmers)
    {
        if (aantalZwemmers <= aantalBanen)
        {
            return "Iedereen krijgt een eigen baan.";
        }

        int perBaan = aantalZwemmers / aantalBanen;
        int rest = aantalZwemmers % aantalBanen;

        if (rest == 0)
        {
            return $"Er zwemmen {perBaan} zwemmers per baan.";
        }

        return $"Er zwemmen {perBaan} zwemmers per baan, {rest} banen krijgen er één extra.";
    }

    private const int AantalBanen = 6;

    [HttpGet("bezoek/{leeftijd}/{dag}/{graden}/{aantalZwemmers}")]
    public string GetBezoek(int leeftijd, string dag, int graden, int aantalZwemmers)
    {
        string tarief = TariefVoor(leeftijd, dag);
        if (tarief == OnbekendeDag)
        {
            return OnbekendeDag;
        }

        return $"{tarief} {TemperatuurberichtVoor(graden)} {DrukteberichtVoor(AantalBanen, aantalZwemmers)}";
    }
}
