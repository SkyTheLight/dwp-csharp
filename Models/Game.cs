using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Game : Content
{
    [Required]
    [MaxLength(50)]
    public string GameType { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Developer { get; set; }

    public int ReleaseYear { get; set; }

    public List<string> Platforms { get; set; } = new();
    public List<string> Genre { get; set; } = new();
    public List<string> Artwork { get; set; } = new();

    private List<int> _ratings = new();
}
