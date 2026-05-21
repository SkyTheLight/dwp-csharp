namespace WebApplication1.DTOs;

public class GameCreateDTO
{
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string GameType { get; set; } = string.Empty;
    public string? Developer { get; set; }
    public int ReleaseYear { get; set; }
    public List<string> Platforms { get; set; } = new();
    public List<string> Genre { get; set; } = new();
    public List<string> Artwork { get; set; } = new();
}

public class GameReadDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string GameType { get; set; } = string.Empty;
    public string? Developer { get; set; }
    public int ReleaseYear { get; set; }
    public List<string> Platforms { get; set; } = new();
    public List<string> Genre { get; set; } = new();
    public List<string> Artwork { get; set; } = new();
}
