using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Uitleningen;

public class UitleningWriteDto
{
    public int MateriaalId { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Uitlener { get; set; } = default!;

    [Range(1, 30)]
    public int AantalDagen { get; set; }
}
