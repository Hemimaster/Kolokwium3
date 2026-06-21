namespace Kolokwium3.DTOs;

public class TournamentResponseDto
{
    public string Name { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateOnly Date { get; set; }
}