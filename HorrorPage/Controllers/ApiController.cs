using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HorrorPage.Data;
using HorrorPage.Models;

namespace HorrorPage.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ApiController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("quest/{id}")]
        public async Task<IActionResult> GetQuest(int id)
        {
            var quest = await _context.Quests.FindAsync(id);
            if (quest == null)
            {
                return NotFound();
            }

            var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
            string currentUserName = "";
            string currentUserEmail = "";

            if (isAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    currentUserName = user.UserName ?? "";
                    currentUserEmail = user.Email ?? "";
                }
            }

            return Ok(new
            {
                id = quest.Id,
                title = quest.Title,
                description = quest.Description,
                imageUrl = quest.ImageUrl,
                rating = quest.Rating,
                category = quest.Category,
                playerCount = quest.PlayerCount,
                duration = quest.Duration,
                ageLimit = quest.AgeLimit,
                difficulty = quest.Difficulty,
                scaryLevel = quest.ScaryLevel,
                isAuthenticated = isAuthenticated,
                currentUserName = currentUserName,
                currentUserEmail = currentUserEmail
            });
        }

        [HttpPost("booking")]
        [Authorize]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized(new { success = false, message = "Пользователь не авторизован" });
                }

                var quest = await _context.Quests.FindAsync(request.QuestId);
                if (quest == null)
                {
                    return NotFound(new { success = false, message = "Квест не найден" });
                }

                var booking = new Booking
                {
                    QuestId = request.QuestId,
                    UserId = user.Id,
                    UserName = request.UserName,
                    UserEmail = request.UserEmail,
                    UserPhone = request.UserPhone,
                    BookingDate = request.BookingDate,
                    PreferredTime = DateTime.Parse($"{request.BookingDate:yyyy-MM-dd} {request.PreferredTime}"),
                    PlayerCount = request.PlayerCount,
                    Comment = request.Comment,
                    Status = BookingStatus.Pending,
                    CreatedAt = DateTime.Now
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Заявка успешно создана" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }

    public class BookingRequest
    {
        public int QuestId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPhone { get; set; } = string.Empty;
        public int PlayerCount { get; set; }
        public DateTime BookingDate { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string? Comment { get; set; }
    }
}
