using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Trainingsgroepen;

public class TrainingsgroepWriteDto
{
    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Naam { get; set; } = default!;

    [Required]
    [StringLength(15, MinimumLength = 2)]
    public string Dag { get; set; } = default!;

    [Range(1, 80)]
    public int MaximumLeden { get; set; }
}
