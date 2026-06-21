namespace Kolokwium3.DTOs;

public class PlayerResponseDto
{
    public int PlayerId { get; set; }
    public string NickName { get; set; } = null!;
    public string Country { get; set; } = null!;
    public List<ResultResponseDto> Results { get; set; } = [];
}