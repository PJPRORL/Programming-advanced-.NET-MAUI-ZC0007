using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Verblijven;

public class VerblijfWriteDto
{
    [Required(ErrorMessage = "Een verblijf moet een naam hebben.")]
    [StringLength(30, ErrorMessage = "De naam van een verblijf telt hoogstens 30 tekens.")]
    public string Naam { get; set; } = default!;

    [Range(1, 50, ErrorMessage = "Een verblijf heeft plaats voor 1 tot 50 dieren.")]
    public int Capaciteit { get; set; }

    public DateTime InGebruikSinds { get; set; }
}
