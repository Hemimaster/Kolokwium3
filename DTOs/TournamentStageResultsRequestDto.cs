using System.ComponentModel.DataAnnotations;

namespace Kolokwium3.DTOs;

public class TournamentStageResultsRequestDto
{
    [Required]
    [MaxLength(100)]
    public string TournamentName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string ArenaName { get; set; } = null!;

    [Required]
    [MinLength(1)]
    public List<PlayerResultRequestDto> Results { get; set; } = [];
    
}