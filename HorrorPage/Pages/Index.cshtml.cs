using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HorrorPage.Data;
using HorrorPage.Models;

namespace HorrorPage.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Quest> Quests { get; set; } = new();
        public string SearchQuery { get; set; } = string.Empty;
        public string SelectedCategory { get; set; } = string.Empty;

        public async Task OnGetAsync(string search, string category)
        {
            SearchQuery = search ?? string.Empty;
            SelectedCategory = category ?? string.Empty;

            var query = _context.Quests.AsQueryable();

            if (!string.IsNullOrEmpty(SearchQuery))
            {
                query = query.Where(q => q.Title.Contains(SearchQuery) || q.Description.Contains(SearchQuery));
            }

            if (!string.IsNullOrEmpty(SelectedCategory))
            {
                query = query.Where(q => q.Category == SelectedCategory);
            }

            Quests = await query.OrderByDescending(q => q.Rating).ToListAsync();
        }
    }
}
