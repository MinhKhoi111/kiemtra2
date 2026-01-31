using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCMSystem.Data;
using PCMSystem.Models;

namespace PCMSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MembersApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MembersApiController(ApplicationDbContext context) => _context = context;

    /// <summary>Lấy danh sách hội viên</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Member>>> GetMembers([FromQuery] bool? activeOnly = true)
    {
        var query = _context.Members.AsQueryable();
        if (activeOnly == true) query = query.Where(m => m.Status == "Active");
        return await query.OrderBy(m => m.FullName).ToListAsync();
    }

    /// <summary>Lấy chi tiết hội viên theo ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Member>> GetMember(int id)
    {
        var member = await _context.Members.FindAsync(id);
        return member == null ? NotFound() : member;
    }

    /// <summary>Tạo hội viên mới</summary>
    [HttpPost]
    public async Task<ActionResult<Member>> PostMember([FromBody] MemberCreateDto dto)
    {
        var member = new Member
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            DOB = dto.DOB,
            IdentityUserId = Guid.NewGuid().ToString(),
            JoinDate = DateTime.Now,
            RankLevel = 1.0,
            Status = "Active"
        };
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member);
    }

    /// <summary>Cập nhật hội viên</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMember(int id, [FromBody] MemberUpdateDto dto)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return NotFound();
        if (dto.FullName != null) member.FullName = dto.FullName;
        if (dto.PhoneNumber != null) member.PhoneNumber = dto.PhoneNumber;
        if (dto.DOB.HasValue) member.DOB = dto.DOB;
        if (dto.RankLevel.HasValue) member.RankLevel = dto.RankLevel.Value;
        if (dto.Status != null) member.Status = dto.Status;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Xóa/Ẩn hội viên (chuyển sang Inactive)</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return NotFound();
        member.Status = "Inactive";
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public record MemberCreateDto(string FullName, string PhoneNumber, DateTime? DOB);
public record MemberUpdateDto(string? FullName, string? PhoneNumber, DateTime? DOB, double? RankLevel, string? Status);
