namespace Kolokwium3.DTOs;

public class ResultResponseDto
{
    public TournamentResponseDto Tournament { get; set; } = null!;
    public ArenaResponseDto Arena { get; set; } = null!;
    public int NumberOfRounds { get; set; }
    public int Score { get; set; }
    public int Position { get; set; }
}
