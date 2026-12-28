namespace WebApi.DTOs.Uitleningen;

public class UitleningDto
{
    public int Id { get; set; }
    public string MateriaalNaam { get; set; } = default!;
    public string Uitlener { get; set; } = default!;
    public int AantalDagen { get; set; }
}
