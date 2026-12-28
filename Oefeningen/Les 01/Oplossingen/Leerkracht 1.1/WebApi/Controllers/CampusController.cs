using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("campus")]
public class CampusController : ControllerBase
{
    [HttpGet]
    public string GetWelkom()
    {
        return "Welkom bij Northwind College!";
    }

    [HttpGet("welkom/{naam}")]
    public string GetWelkomMetNaam(string naam)
    {
        return $"Welkom bij Northwind College, {naam}!";
    }

    [HttpGet("gebouw/{gebouw}")]
    public string GetGebouw(string gebouw)
    {
        return gebouw.ToLower() switch
        {
            "bibliotheek" => "In de bibliotheek kan je studeren en boeken ontlenen.",
            "sport" => "In het sportgebouw vind je de fitnessruimte en indoor sportzalen.",
            "technologie" => "In het technologiegebouw vind je de computerlokalen.",
            _ => "Sorry, we hebben geen informatie over dit gebouw."
        };
    }

    [HttpGet("les/{minuten}")]
    public string GetAdvies(int minuten)
    {
        if (minuten < 10)
        {
            return "Ga nu naar je leslokaal.";
        }

        if (minuten <= 30)
        {
            return "Je hebt nog even tijd voor je les begint.";
        }

        return "Je hebt nog ruim voldoende tijd voor je les.";
    }
}
