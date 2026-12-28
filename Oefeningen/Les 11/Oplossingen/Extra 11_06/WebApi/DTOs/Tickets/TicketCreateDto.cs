using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Tickets;

public class TicketCreateDto
{
    [Required(ErrorMessage = "Een ticket moet op naam staan.")]
    [StringLength(100, ErrorMessage = "De naam telt hoogstens 100 tekens.")]
    public string Naam { get; set; } = default!;

    [Range(1, 20, ErrorMessage = "De rij ligt tussen 1 en 20.")]
    public int Rij { get; set; }

    [Range(1, 30, ErrorMessage = "De stoel ligt tussen 1 en 30.")]
    public int Stoel { get; set; }

    [Range(0.01, 500, ErrorMessage = "De prijs ligt tussen 0,01 en 500 euro.")]
    public double Prijs { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een concert.")]
    public int ConcertId { get; set; }
}
