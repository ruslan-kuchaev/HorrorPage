namespace HorrorPage.Models
{
    public class Quest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string Category { get; set; } = string.Empty;
        public int PlayerCount { get; set; }
        public int Duration { get; set; } // в минутах
        public int AgeLimit { get; set; }
        public int Difficulty { get; set; } // уровень сложности 1-5
        public int ScaryLevel { get; set; } // уровень страшности 1-5
        public int CompletedCount { get; set; }
    }
}
