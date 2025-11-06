using ConEF.DAL;
using ConEF.Services;

namespace ConsoleEF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            while (true)
            {
                Console.WriteLine("=== МЕНЮ ИГР ===");
                Console.WriteLine("1  - добавить игру");
                Console.WriteLine("2  - вывести все игры");
                Console.WriteLine("3  - удалить игру (по названию и студии)");
                Console.WriteLine("4  - изменить данные игры");
                Console.WriteLine("--- Поиск ---");
                Console.WriteLine("5  - поиск по названию игры");
                Console.WriteLine("6  - поиск по названию студии");
                Console.WriteLine("7  - поиск по студии и игре");
                Console.WriteLine("8  - поиск по жанру");
                Console.WriteLine("9  - поиск по году релиза");
                Console.WriteLine("--- Аналитика ---");
                Console.WriteLine("10 - все однопользовательские");
                Console.WriteLine("11 - все многопользовательские");
                Console.WriteLine("12 - игра с максимальными продажами");
                Console.WriteLine("13 - игра с минимальными продажами");
                Console.WriteLine("14 - ТОП-3 популярных");
                Console.WriteLine("15 - ТОП-3 непопулярных");
                Console.WriteLine("0  - выход");
                Console.Write("Введите: ");

                var input = Console.ReadLine();
                Console.WriteLine();

                switch (input)
                {
                    case "1": GameService.AddGame(db); break;
                    case "2": GameService.ListGames(db); break;
                    case "3": GameService.RemoveGame(db); break;
                    case "4": GameService.UpdateGame(db); break;

                    case "5": GameService.FindByTitle(db); break;
                    case "6": GameService.FindByStudio(db); break;
                    case "7": GameService.FindByStudioAndTitle(db); break;
                    case "8": GameService.FindByGenre(db); break;
                    case "9": GameService.FindByYear(db); break;

                    case "10": GameService.ShowSingleplayer(db); break;
                    case "11": GameService.ShowMultiplayer(db); break;
                    case "12": GameService.ShowMaxSold(db); break;
                    case "13": GameService.ShowMinSold(db); break;
                    case "14": GameService.ShowTop3Popular(db); break;
                    case "15": GameService.ShowTop3Unpopular(db); break;

                    case "0": return;
                    default: Console.WriteLine("Ошибка! Выберите пункт меню.\n"); break;
                }
            }
        }
    }
}
