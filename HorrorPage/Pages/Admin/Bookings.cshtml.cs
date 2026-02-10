using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HorrorPage.Data;
using HorrorPage.Models;

namespace HorrorPage.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class BookingsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BookingsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Booking> Bookings { get; set; } = new();

        public async Task OnGetAsync()
        {
            Bookings = await _context.Bookings
                .Include(b => b.Quest)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostApproveAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                booking.Status = BookingStatus.Approved;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                booking.Status = BookingStatus.Rejected;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
