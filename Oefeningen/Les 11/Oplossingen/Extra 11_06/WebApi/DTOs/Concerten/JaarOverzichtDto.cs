namespace WebApi.DTOs.Concerten;

public class JaarOverzichtDto
{
    public int Jaar { get; set; }
    public int AantalConcerten { get; set; }
    public double Opbrengst { get; set; }
    public List<JaarTicketDto> Tickets { get; set; } = new();
}
