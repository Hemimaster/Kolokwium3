using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium3.Entities;

[Table("Player")]
public class Player
{
    [Key]
    public int PlayerId { get; set; }

    [MaxLength(50)]
    public string NickName { get; set; } = null!;

    [MaxLength(50)]
    public string Country { get; set; } = null!;

    public ICollection<PlayerResult> PlayerResults { get; set; } = [];
}