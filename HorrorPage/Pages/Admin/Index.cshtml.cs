using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HorrorPage.Data;
using HorrorPage.Models;

namespace HorrorPage.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Quest> Quests { get; set; } = new();

        public async Task OnGetAsync()
        {
            Quests = await _context.Quests.OrderByDescending(q => q.Id).ToListAsync();
        }
    }
}
