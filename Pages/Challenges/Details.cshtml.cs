using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PCMSystem.Data;
using PCMSystem.Models;

namespace PCMSystem.Pages.Challenges
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Challenge Challenge { get; set; } = default!;
        public List<Member> Participants { get; set; } = new();
        public bool IsUserParticipant { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var challenge = await _context.Challenges
                .Include(c => c.Creator)
                .Include(c => c.Participants)
                    .ThenInclude(p => p.Member)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (challenge == null)
            {
                return NotFound();
            }

            Challenge = challenge;
            Participants = challenge.Participants.Select(p => p.Member).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostJoinAsync(int id)
        {
            var challenge = await _context.Challenges
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (challenge == null)
            {
                return NotFound();
            }

            if (challenge.Status == "Closed" || challenge.Status == "Completed")
            {
                ModelState.AddModelError("", "Kèo này không còn mở để tham gia!");
                return RedirectToPage();
            }

            // Lấy user ID từ User.Identity (cần có cách để lấy Member ID)
            // Tạm thời skip phần này, sẽ cập nhật khi có authentication

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}
