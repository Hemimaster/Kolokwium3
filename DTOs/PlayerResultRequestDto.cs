using System.ComponentModel.DataAnnotations;

namespace Kolokwium3.DTOs;

public class PlayerResultRequestDto
{
    [Range(1, int.MaxValue)]
    public int PlayerId { get; set; }

    [Range(1, int.MaxValue)]
    public int Position { get; set; }

    [Range(0, int.MaxValue)]
    public int Score { get; set; }
}