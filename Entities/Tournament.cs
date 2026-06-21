using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium3.Entities;

[Table("Tournament")]
public class Tournament
{
    
    [Key]
    public int TournamentId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(100)]
    public string Location { get; set; } = null!;

    public DateTime Date { get; set; }

    public ICollection<TournamentStage> TournamentStages { get; set; } = [];
}