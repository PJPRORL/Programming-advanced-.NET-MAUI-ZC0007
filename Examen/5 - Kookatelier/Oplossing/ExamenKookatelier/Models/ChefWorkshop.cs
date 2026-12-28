namespace ExamenKookatelier.Models;

public class ChefWorkshop
{
    public int Id { get; set; }
    public int WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }
    public int ChefId { get; set; }
    public Chef? Chef { get; set; }
}
