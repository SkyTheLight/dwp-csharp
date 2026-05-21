using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GamesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameReadDTO>>> GetAll()
    {
        var games = await _context.Games.ToListAsync();

        var dtos = games.Select(g => new GameReadDTO
        {
            Id = g.Id,
            Title = g.Title,
            Slug = g.Slug,
            GameType = g.GameType,
            Developer = g.Developer,
            ReleaseYear = g.ReleaseYear,
            Platforms = g.Platforms,
            Genre = g.Genre,
            Artwork = g.Artwork
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GameReadDTO>> GetById(int id)
    {
        var game = await _context.Games.FindAsync(id);

        if (game == null)
            return NotFound();

        var dto = new GameReadDTO
        {
            Id = game.Id,
            Title = game.Title,
            Slug = game.Slug,
            GameType = game.GameType,
            Developer = game.Developer,
            ReleaseYear = game.ReleaseYear,
            Platforms = game.Platforms,
            Genre = game.Genre,
            Artwork = game.Artwork
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<GameReadDTO>> Create(GameCreateDTO dto)
    {
        var game = new Game
        {
            Title = dto.Title,
            Slug = dto.Slug,
            GameType = dto.GameType,
            Developer = dto.Developer,
            ReleaseYear = dto.ReleaseYear,
            Platforms = dto.Platforms,
            Genre = dto.Genre,
            Artwork = dto.Artwork
        };

        _context.Games.Add(game);
        await _context.SaveChangesAsync();

        var readDto = new GameReadDTO
        {
            Id = game.Id,
            Title = game.Title,
            Slug = game.Slug,
            GameType = game.GameType,
            Developer = game.Developer,
            ReleaseYear = game.ReleaseYear,
            Platforms = game.Platforms,
            Genre = game.Genre,
            Artwork = game.Artwork
        };

        return CreatedAtAction(nameof(GetById), new { id = game.Id }, readDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, GameCreateDTO dto)
    {
        var game = await _context.Games.FindAsync(id);

        if (game == null)
            return NotFound();

        game.Title = dto.Title;
        game.Slug = dto.Slug;
        game.GameType = dto.GameType;
        game.Developer = dto.Developer;
        game.ReleaseYear = dto.ReleaseYear;
        game.Platforms = dto.Platforms;
        game.Genre = dto.Genre;
        game.Artwork = dto.Artwork;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var game = await _context.Games.FindAsync(id);

        if (game == null)
            return NotFound();

        _context.Games.Remove(game);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
