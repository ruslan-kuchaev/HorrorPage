using HorrorPage.Models;

namespace HorrorPage.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Quests.Any())
            {
                return; // БД уже заполнена
            }

            var quests = new Quest[]
            {
                new Quest
                {
                    Title = "Мара. Пожиратель снов",
                    Description = "Вы попали в ловушку кошмаров. Сможете ли вы выбраться?",
                    ImageUrl = "/images/quests/mara.jpg",
                    Rating = 9.04,
                    Category = "страшно",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 18,
                    Difficulty = 5,
                    ScaryLevel = 5,
                    CompletedCount = 1234
                },
                new Quest
                {
                    Title = "Good Night: Отель Ужасов",
                    Description = "Добро пожаловать в отель, из которого невозможно выйти",
                    ImageUrl = "/images/quests/good-night.jpg",
                    Rating = 8.91,
                    Category = "страшно",
                    PlayerCount = 6,
                    Duration = 60,
                    AgeLimit = 18,
                    Difficulty = 4,
                    ScaryLevel = 5,
                    CompletedCount = 2156
                },
                new Quest
                {
                    Title = "По ту сторону экрана",
                    Description = "Реальность и виртуальность переплелись",
                    ImageUrl = "/images/quests/screen.jpg",
                    Rating = 8.89,
                    Category = "страшно",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 14,
                    Difficulty = 3,
                    ScaryLevel = 4,
                    CompletedCount = 987
                },
                new Quest
                {
                    Title = "Охотники на привидений",
                    Description = "Станьте настоящими охотниками за паранормальным",
                    ImageUrl = "/images/quests/ghostbusters.jpg",
                    Rating = 8.56,
                    Category = "приключения",
                    PlayerCount = 6,
                    Duration = 60,
                    AgeLimit = 8,
                    Difficulty = 2,
                    ScaryLevel = 1,
                    CompletedCount = 3421
                },
                new Quest
                {
                    Title = "Убежище 13. Возрождение",
                    Description = "Постапокалиптический мир ждет своих героев",
                    ImageUrl = "/images/quests/vault13.jpg",
                    Rating = 9.17,
                    Category = "приключения",
                    PlayerCount = 5,
                    Duration = 75,
                    AgeLimit = 16,
                    Difficulty = 5,
                    ScaryLevel = 2,
                    CompletedCount = 2890
                },
                new Quest
                {
                    Title = "Академия Гудини",
                    Description = "Научитесь магии у великого мастера",
                    ImageUrl = "/images/quests/houdini.jpg",
                    Rating = 8.97,
                    Category = "приключения",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 12,
                    Difficulty = 3,
                    ScaryLevel = 1,
                    CompletedCount = 1567
                },
                new Quest
                {
                    Title = "Шерлок против Мориарти",
                    Description = "Детективное противостояние века",
                    ImageUrl = "/images/quests/sherlock.jpg",
                    Rating = 9.02,
                    Category = "детектив",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 8,
                    Difficulty = 3,
                    ScaryLevel = 1,
                    CompletedCount = 4123
                },
                new Quest
                {
                    Title = "Код да Винчи",
                    Description = "Раскройте тайны великого мастера",
                    ImageUrl = "/images/quests/davinci.jpg",
                    Rating = 9.00,
                    Category = "детектив",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 8,
                    Difficulty = 3,
                    ScaryLevel = 1,
                    CompletedCount = 3890
                },
                new Quest
                {
                    Title = "Поворот не туда",
                    Description = "Один неверный поворот изменит все",
                    ImageUrl = "/images/quests/wrong-turn.jpg",
                    Rating = 9.60,
                    Category = "страшно",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 18,
                    Difficulty = 5,
                    ScaryLevel = 5,
                    CompletedCount = 2341
                },
                new Quest
                {
                    Title = "Фродо: приключения под горой",
                    Description = "Эпическое путешествие в мир Средиземья",
                    ImageUrl = "/images/quests/frodo.jpg",
                    Rating = 9.50,
                    Category = "приключения",
                    PlayerCount = 6,
                    Duration = 90,
                    AgeLimit = 12,
                    Difficulty = 4,
                    ScaryLevel = 2,
                    CompletedCount = 1876
                },
                new Quest
                {
                    Title = "Логово зверя",
                    Description = "Войдите в логово, если осмелитесь",
                    ImageUrl = "/images/quests/beast.jpg",
                    Rating = 9.33,
                    Category = "страшно",
                    PlayerCount = 6,
                    Duration = 60,
                    AgeLimit = 12,
                    Difficulty = 5,
                    ScaryLevel = 4,
                    CompletedCount = 1654
                },
                new Quest
                {
                    Title = "Шахта",
                    Description = "Спуститесь в заброшенную шахту",
                    ImageUrl = "/images/quests/mine.jpg",
                    Rating = 9.00,
                    Category = "страшно",
                    PlayerCount = 4,
                    Duration = 60,
                    AgeLimit = 12,
                    Difficulty = 3,
                    ScaryLevel = 3,
                    CompletedCount = 2109
                }
            };

            context.Quests.AddRange(quests);
            context.SaveChanges();
        }
    }
}
