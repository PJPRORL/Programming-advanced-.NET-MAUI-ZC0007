using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.FietsAccessoires;

public class FietsAccessoireWriteDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Kies een fiets.")]
    public int FietsId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een accessoire.")]
    public int AccessoireId { get; set; }

    [Range(1, 5, ErrorMessage = "Een fiets krijgt 1 tot 5 stuks van een accessoire.")]
    public double Aantal { get; set; }
}
