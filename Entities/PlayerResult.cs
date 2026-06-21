using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium3.Entities;

[Table("PlayerResult")]
[PrimaryKey(nameof(TournamentStageId), nameof(PlayerId))]
public class PlayerResult
{
    [ForeignKey(nameof(TournamentStage))]
    public int TournamentStageId { get; set; }

    [ForeignKey(nameof(Player))]
    public int PlayerId { get; set; }

    public int Score { get; set; }
    public int Position { get; set; }

    public TournamentStage TournamentStage { get; set; } = null!;
    public Player Player { get; set; } = null!;
}