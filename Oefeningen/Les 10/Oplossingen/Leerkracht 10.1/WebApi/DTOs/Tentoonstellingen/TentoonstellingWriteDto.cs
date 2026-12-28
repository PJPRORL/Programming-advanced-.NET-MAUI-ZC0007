using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Tentoonstellingen;

public class TentoonstellingWriteDto
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Titel { get; set; } = default!;

    [Required]
    [StringLength(300)]
    public string Beschrijving { get; set; } = default!;

    [Range(1, 5000)]
    public int MaximaalAantalBezoekers { get; set; }
}
