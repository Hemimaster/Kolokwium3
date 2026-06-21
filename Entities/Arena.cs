using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium3.Entities;

[Table("Arena")]
public class Arena
{
    
    [Key]
    public int ArenaId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public int Capacity { get; set; }
    
    public ICollection<TournamentStage> TournamentStages { get; set; } = [];
    
}