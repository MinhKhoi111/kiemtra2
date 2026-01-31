using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCMSystem.Data;
using PCMSystem.Models;

namespace PCMSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ChallengesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ChallengesApiController(ApplicationDbContext context) => _context = context;

    /// <summary>Lấy danh sách kèo</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Challenge>>> GetChallenges([FromQuery] string? status = "Open")
    {
        var query = _context.Challenges.Include(c => c.Creator).Include(c => c.Participants).AsQueryable();
        if (!string.IsNullOrEmpty(status)) query = query.Where(c => c.Status == status);
        return await query.OrderByDescending(c => c.CreatedDate).ToListAsync();
    }

    /// <summary>Lấy chi tiết kèo theo ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Challenge>> GetChallenge(int id)
    {
        var c = await _context.Challenges
            .Include(x => x.Creator)
            .Include(x => x.Participants)
            .ThenInclude(p => p.Member)
            .FirstOrDefaultAsync(x => x.Id == id);
        return c == null ? NotFound() : c;
    }

    /// <summary>Tạo kèo mới</summary>
    [HttpPost]
    public async Task<ActionResult<Challenge>> PostChallenge([FromBody] ChallengeCreateDto dto)
    {
        var creator = await _context.Members.FirstOrDefaultAsync(m => m.Status == "Active");
        if (creator == null) return BadRequest("Cần ít nhất 1 hội viên để tạo kèo!");

        if (string.IsNullOrWhiteSpace(dto.Title)) return BadRequest("Tiêu đề không được để trống!");
        if (string.IsNullOrWhiteSpace(dto.RewardDescription)) return BadRequest("Mô tả phần thưởng không được để trống!");
        if (dto.Mode == 2 && dto.EntryFee <= 0) return BadRequest("Mini-game cần lệ phí > 0!");

        var challenge = new Challenge
        {
            Title = dto.Title.Trim(),
            Description = dto.Description ?? "",
            Mode = dto.Mode,
            RewardDescription = dto.RewardDescription.Trim(),
            EntryFee = dto.EntryFee,
            CreatorId = creator.Id,
            Status = "Open"
        };
        _context.Challenges.Add(challenge);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetChallenge), new { id = challenge.Id }, challenge);
    }

    /// <summary>Tham gia kèo</summary>
    [HttpPost("{id}/join")]
    public async Task<IActionResult> JoinChallenge(int id, [FromBody] JoinChallengeDto dto)
    {
        var challenge = await _context.Challenges.FindAsync(id);
        if (challenge == null) return NotFound();
        if (challenge.Status != "Open") return BadRequest("Kèo đã đóng!");
        var exists = await _context.Participants.AnyAsync(p => p.ChallengeId == id && p.MemberId == dto.MemberId);
        if (exists) return BadRequest("Đã tham gia kèo!");
        _context.Participants.Add(new Participant { ChallengeId = id, MemberId = dto.MemberId });
        await _context.SaveChangesAsync();
        return Ok(new { Message = "Tham gia kèo thành công!" });
    }

    /// <summary>Cập nhật kèo</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutChallenge(int id, [FromBody] ChallengeUpdateDto dto)
    {
        var c = await _context.Challenges.FindAsync(id);
        if (c == null) return NotFound();
        if (dto.Title != null) c.Title = dto.Title;
        if (dto.Status != null) c.Status = dto.Status;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public record ChallengeCreateDto(string Title, string? Description, int Mode, string RewardDescription, decimal EntryFee = 0);
public record ChallengeUpdateDto(string? Title, string? Status);
public record JoinChallengeDto(int MemberId);
