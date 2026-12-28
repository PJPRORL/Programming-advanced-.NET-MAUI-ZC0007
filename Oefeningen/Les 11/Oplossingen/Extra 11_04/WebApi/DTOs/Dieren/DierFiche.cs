using WebApi.Models;

namespace WebApi.DTOs.Dieren;

public class DierFiche
{
    public DierDto Dier { get; set; } = default!;
    public bool IsJong { get; set; }
    public int AantalVanDezelfdeSoort { get; set; }
    public bool IsOudsteVanDeSoort { get; set; }
}
