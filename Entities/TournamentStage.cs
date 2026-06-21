using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Kolokwium3.Entities;

[Table("TournamentStage")]
public class TournamentStage
{
    [Key]
    public int TournamentStageId { get; set; }

    [ForeignKey(nameof(Arena))]
    public int ArenaId { get; set; }

    [ForeignKey(nameof(Tournament))]
    public int TournamentId { get; set; }

    public int NumberOfRounds { get; set; }
    public int? BestScore { get; set; }

    public Arena Arena { get; set; } = null!;
    public Tournament Tournament { get; set; } = null!;

    public ICollection<PlayerResult> PlayerResults { get; set; } = [];
}