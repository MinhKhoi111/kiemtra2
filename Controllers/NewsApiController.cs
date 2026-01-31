using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCMSystem.Data;
using PCMSystem.Models;

namespace PCMSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NewsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NewsApiController(ApplicationDbContext context) => _context = context;

    /// <summary>Lấy danh sách tin tức (đã publish)</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<News>>> GetNews([FromQuery] int? limit = 10)
    {
        return await _context.News
            .Where(n => n.IsPublished)
            .OrderByDescending(n => n.PostedDate)
            .Take(limit ?? 10)
            .ToListAsync();
    }

    /// <summary>Lấy chi tiết tin tức theo ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<News>> GetNewsById(int id)
    {
        var n = await _context.News.FindAsync(id);
        return n == null ? NotFound() : n;
    }

    /// <summary>Tạo tin tức mới</summary>
    [HttpPost]
    public async Task<ActionResult<News>> PostNews([FromBody] NewsCreateDto dto)
    {
        var news = new News
        {
            Title = dto.Title,
            Content = dto.Content,
            Author = dto.Author ?? "Admin",
            IsPublished = dto.IsPublished
        };
        _context.News.Add(news);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetNewsById), new { id = news.Id }, news);
    }

    /// <summary>Cập nhật tin tức</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutNews(int id, [FromBody] NewsUpdateDto dto)
    {
        var n = await _context.News.FindAsync(id);
        if (n == null) return NotFound();
        if (dto.Title != null) n.Title = dto.Title;
        if (dto.Content != null) n.Content = dto.Content;
        if (dto.Author != null) n.Author = dto.Author;
        if (dto.IsPublished.HasValue) n.IsPublished = dto.IsPublished.Value;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Xóa tin tức</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNews(int id)
    {
        var n = await _context.News.FindAsync(id);
        if (n == null) return NotFound();
        _context.News.Remove(n);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public record NewsCreateDto(string Title, string Content, string? Author, bool IsPublished = true);
public record NewsUpdateDto(string? Title, string? Content, string? Author, bool? IsPublished);
