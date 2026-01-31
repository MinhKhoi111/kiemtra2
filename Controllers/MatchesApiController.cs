using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCMSystem.Data;
using PCMSystem.Models;

namespace PCMSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MatchesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MatchesApiController(ApplicationDbContext context) => _context = context;

    /// <summary>Lấy danh sách trận đấu</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Match>>> GetMatches()
    {
        return await _context.Matches
            .Include(m => m.Winner1).Include(m => m.Winner2)
            .Include(m => m.Loser1).Include(m => m.Loser2)
            .Include(m => m.Challenge)
            .OrderByDescending(m => m.MatchDate).ToListAsync();
    }

    /// <summary>Lấy chi tiết trận đấu</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Match>> GetMatch(int id)
    {
        var m = await _context.Matches
            .Include(x => x.Winner1).Include(x => x.Winner2)
            .Include(x => x.Loser1).Include(x => x.Loser2)
            .Include(x => x.Challenge)
            .FirstOrDefaultAsync(x => x.Id == id);
        return m == null ? NotFound() : m;
    }

    /// <summary>Ghi nhận trận đấu mới (tự động cập nhật Rank nếu IsRanked)</summary>
    [HttpPost]
    public async Task<ActionResult<Match>> PostMatch([FromBody] MatchCreateDto dto)
    {
        if (dto.Format == 0) // Singles
        {
            if (dto.Winner1Id == dto.Loser1Id) return BadRequest("Người thắng và thua không thể giống nhau!");
        }
        else if (dto.Format == 1) // Doubles
        {
            var ids = new[] { dto.Winner1Id, dto.Winner2Id ?? 0, dto.Loser1Id, dto.Loser2Id ?? 0 };
            if (ids.Distinct().Count() != 4) return BadRequest("Một người không thể xuất hiện 2 lần trong trận!");
        }

        var match = new Match
        {
            Format = dto.Format,
            Winner1Id = dto.Winner1Id,
            Winner2Id = dto.Format == 1 ? dto.Winner2Id : null,
            Loser1Id = dto.Loser1Id,
            Loser2Id = dto.Format == 1 ? dto.Loser2Id : null,
            ChallengeId = dto.ChallengeId > 0 ? dto.ChallengeId : null,
            IsRanked = dto.IsRanked,
            Notes = dto.Notes ?? ""
        };

        if (dto.IsRanked)
        {
            var w1 = await _context.Members.FindAsync(dto.Winner1Id);
            var l1 = await _context.Members.FindAsync(dto.Loser1Id);
            if (w1 != null) w1.RankLevel = Math.Min(10.0, w1.RankLevel + 0.1);
            if (l1 != null) l1.RankLevel = Math.Max(0.0, l1.RankLevel - 0.1);
            if (dto.Format == 1 && dto.Winner2Id.HasValue && dto.Loser2Id.HasValue)
            {
                var w2 = await _context.Members.FindAsync(dto.Winner2Id);
                var l2 = await _context.Members.FindAsync(dto.Loser2Id);
                if (w2 != null) w2.RankLevel = Math.Min(10.0, w2.RankLevel + 0.1);
                if (l2 != null) l2.RankLevel = Math.Max(0.0, l2.RankLevel - 0.1);
            }
        }

        if (dto.ChallengeId.HasValue && dto.ChallengeId > 0)
        {
            var ch = await _context.Challenges.Include(c => c.Participants).FirstOrDefaultAsync(c => c.Id == dto.ChallengeId);
            if (ch != null && ch.Mode == 2) { ch.Status = "Completed"; ch.CompletedDate = DateTime.Now; }
        }

        _context.Matches.Add(match);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMatch), new { id = match.Id }, match);
    }
}

public record MatchCreateDto(int Format, int Winner1Id, int? Winner2Id, int Loser1Id, int? Loser2Id, int? ChallengeId, bool IsRanked, string? Notes);
