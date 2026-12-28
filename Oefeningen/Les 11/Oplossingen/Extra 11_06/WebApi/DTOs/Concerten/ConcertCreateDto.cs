using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Concerten;

public class ConcertCreateDto
{
    [Required(ErrorMessage = "Een concert moet een titel hebben.")]
    [StringLength(100, ErrorMessage = "De titel telt hoogstens 100 tekens.")]
    public string Titel { get; set; } = default!;

    public DateTime Datum { get; set; }
}
