namespace HorrorPage.Models
{
    public enum BookingStatus
    {
        Pending,    // Ожидает
        Approved,   // Одобрено
        Rejected    // Отклонено
    }

    public class Booking
    {
        public int Id { get; set; }
        public int QuestId { get; set; }
        public Quest? Quest { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPhone { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public DateTime PreferredTime { get; set; }
        public int PlayerCount { get; set; }
        public string? Comment { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
