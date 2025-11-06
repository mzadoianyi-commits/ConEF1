using ConEF.DAL;
using Microsoft.EntityFrameworkCore;

namespace ConEF.Services
{
    public static class GameService
    {


        public static void AddGame(AppDbContext db)
        {
            Console.Write("Введите название игры: ");
            var title = Console.ReadLine()!.Trim();

            Console.Write("Введите название студии: ");
            var studio = Console.ReadLine()!.Trim();

        
            bool exists = db.Games.Any(g => g.Title == title && g.Studio == studio);
            if (exists)
            {
                Console.WriteLine("Такая игра уже существует.\n");
                return;
            }

            Console.Write("Введите жанр: ");
            var genre = Console.ReadLine()!.Trim();

            int year = ReadInt("Введите год релиза: ");

            bool sp = ReadBool("Однопользовательская? (y/n): ");
            bool mp = ReadBool("Многопользовательская? (y/n): ");

            int sold = ReadInt("Введите количество проданных копий: ");

            var game = new Game
            {
                Title = title,
                Studio = studio,
                Genre = genre,
                ReleaseYear = year,
                IsSingleplayer = sp,
                IsMultiplayer = mp,
                Sold = sold
            };

            db.Games.Add(game);
            db.SaveChanges();
            Console.WriteLine("Игра успешно добавлена!\n");
        }

        public static void ListGames(AppDbContext db)
        {
            var games = db.Games.AsNoTracking().OrderBy(g => g.Id).ToList();
            if (games.Count == 0) { Console.WriteLine("В базе пока нет игр.\n"); return; }

            Console.WriteLine("Список игр:");
            foreach (var g in games)
            {
                PrintGame(g);
                Console.WriteLine("------------------------------");
            }
            Console.WriteLine();
        }

        public static void RemoveGame(AppDbContext db)
        {
            Console.Write("Введите название студии: ");
            var studio = Console.ReadLine()!.Trim();
            Console.Write("Введите название игры: ");
            var title = Console.ReadLine()!.Trim();

            var entity = db.Games.FirstOrDefault(g => g.Title == title && g.Studio == studio);
            if (entity == null) { Console.WriteLine("Игра не найдена.\n"); return; }

            if (!ReadBool($"Удалить \"{entity.Title}\" ({entity.Studio})? (y/n): "))
            {
                Console.WriteLine("Удаление отменено.\n");
                return;
            }

            db.Games.Remove(entity);
            db.SaveChanges();
            Console.WriteLine("Игра удалена.\n");
        }

        public static void UpdateGame(AppDbContext db)
        {
            Console.Write("Введите название студии: ");
            var studio = Console.ReadLine()!.Trim();
            Console.Write("Введите название игры: ");
            var title = Console.ReadLine()!.Trim();

            var g = db.Games.FirstOrDefault(x => x.Title == title && x.Studio == studio);
            if (g == null) { Console.WriteLine("Игра не найдена.\n"); return; }

            Console.WriteLine("Оставьте поле пустым, чтобы не менять его.");

            Console.Write($"Название ({g.Title}): ");
            var t = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(t)) g.Title = t.Trim();

            Console.Write($"Студия ({g.Studio}): ");
            var st = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(st)) g.Studio = st.Trim();

            Console.Write($"Жанр ({g.Genre}): ");
            var gen = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(gen)) g.Genre = gen.Trim();

            Console.Write($"Год релиза ({g.ReleaseYear}): ");
            var y = Console.ReadLine();
            if (int.TryParse(y, out var year) && year > 0) g.ReleaseYear = year;

            Console.Write($"Однопользовательская ({g.IsSingleplayer}): ");
            var spStr = Console.ReadLine();
            if (TryParseBool(spStr, out var sp)) g.IsSingleplayer = sp;

            Console.Write($"Многопользовательская ({g.IsMultiplayer}): ");
            var mpStr = Console.ReadLine();
            if (TryParseBool(mpStr, out var mp)) g.IsMultiplayer = mp;

            Console.Write($"Продано ({g.Sold}): ");
            var soldStr = Console.ReadLine();
            if (int.TryParse(soldStr, out var sold) && sold >= 0) g.Sold = sold;

    
            bool duplicate = db.Games.AsNoTracking()
                .Any(x => x.Id != g.Id && x.Title == g.Title && x.Studio == g.Studio);
            if (duplicate)
            {
                Console.WriteLine("Ошибка: существует игра с такой же парой Название+Студия.\n");
                return;
            }

            db.SaveChanges();
            Console.WriteLine("Данные игры обновлены.\n");
        }



        public static void FindByTitle(AppDbContext db)
        {
            Console.Write("Введите название игры (или часть): ");
            var title = Console.ReadLine()!.Trim();

            var games = db.Games.AsNoTracking()
                .Where(g => g.Title.Contains(title))
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games);
        }

        public static void FindByStudio(AppDbContext db)
        {
            Console.Write("Введите название студии (или часть): ");
            var studio = Console.ReadLine()!.Trim();

            var games = db.Games.AsNoTracking()
                .Where(g => g.Studio.Contains(studio))
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games);
        }

        public static void FindByStudioAndTitle(AppDbContext db)
        {
            Console.Write("Студия: ");
            var studio = Console.ReadLine()!.Trim();
            Console.Write("Название: ");
            var title = Console.ReadLine()!.Trim();

            var games = db.Games.AsNoTracking()
                .Where(g => g.Studio.Contains(studio) && g.Title.Contains(title))
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games);
        }

        public static void FindByGenre(AppDbContext db)
        {
            Console.Write("Жанр: ");
            var genre = Console.ReadLine()!.Trim();

            var games = db.Games.AsNoTracking()
                .Where(g => g.Genre.Contains(genre))
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games);
        }

        public static void FindByYear(AppDbContext db)
        {
            int year = ReadInt("Год релиза: ");

            var games = db.Games.AsNoTracking()
                .Where(g => g.ReleaseYear == year)
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games);
        }



        public static void ShowSingleplayer(AppDbContext db)
        {
            var games = db.Games.AsNoTracking()
                .Where(g => g.IsSingleplayer)
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games, "Однопользовательские игры:");
        }

        public static void ShowMultiplayer(AppDbContext db)
        {
            var games = db.Games.AsNoTracking()
                .Where(g => g.IsMultiplayer)
                .OrderBy(g => g.Title)
                .ToList();

            PrintListOrEmpty(games, "Многопользовательские игры:");
        }

        public static void ShowMaxSold(AppDbContext db)
        {
            var g = db.Games.AsNoTracking()
                .OrderByDescending(x => x.Sold)
                .FirstOrDefault();

            if (g == null) { Console.WriteLine("Данных нет.\n"); return; }
            Console.WriteLine("Максимальные продажи:");
            PrintGame(g);
            Console.WriteLine();
        }

        public static void ShowMinSold(AppDbContext db)
        {
            var g = db.Games.AsNoTracking()
                .OrderBy(x => x.Sold)
                .FirstOrDefault();

            if (g == null) { Console.WriteLine("Данных нет.\n"); return; }
            Console.WriteLine("Минимальные продажи:");
            PrintGame(g);
            Console.WriteLine();
        }

        public static void ShowTop3Popular(AppDbContext db)
        {
            var games = db.Games.AsNoTracking()
                .OrderByDescending(g => g.Sold)
                .Take(3).ToList();

            PrintListOrEmpty(games, "ТОП-3 популярных:");
        }

        public static void ShowTop3Unpopular(AppDbContext db)
        {
            var games = db.Games.AsNoTracking()
                .OrderBy(g => g.Sold)
                .Take(3).ToList();

            PrintListOrEmpty(games, "ТОП-3 непопулярных:");
        }



        private static void PrintListOrEmpty(List<Game> games, string? header = null)
        {
            if (games.Count == 0) { Console.WriteLine("Ничего не найдено.\n"); return; }
            if (!string.IsNullOrWhiteSpace(header)) Console.WriteLine(header);
            foreach (var g in games)
            {
                PrintGame(g);
                Console.WriteLine("------------------------------");
            }
            Console.WriteLine();
        }

        private static void PrintGame(Game g)
        {
            Console.WriteLine($"Id: {g.Id}, Название: {g.Title}, Студия: {g.Studio}, " +
                              $"Жанр: {g.Genre}, Год: {g.ReleaseYear}, " +
                              $"SP: {g.IsSingleplayer}, MP: {g.IsMultiplayer}, Sold: {g.Sold}");
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out var n) && n >= 0) return n;
                Console.WriteLine("Некорректное число. Попробуйте ещё раз.");
            }
        }

        private static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine()!.Trim().ToLowerInvariant();
                if (s is "y" or "yes" or "т" or "так") return true;
                if (s is "n" or "no" or "н" or "ні") return false;
                Console.WriteLine("Введите y/n.");
            }
        }

        private static bool TryParseBool(string? s, out bool value)
        {
            value = false;
            if (string.IsNullOrWhiteSpace(s)) return false;
            s = s.Trim().ToLowerInvariant();
            if (s is "y" or "yes" or "т" or "так") { value = true; return true; }
            if (s is "n" or "no" or "н" or "ні") { value = false; return true; }
            return false;
        }
    }
}
