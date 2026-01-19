using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AchievementSystem system = new AchievementSystem();
            system.AddAchievement(new Achievement { Id = 1, Name = "Первые шаги", Description = "Начните игру" });
            system.AddAchievement(new Achievement { Id = 2, Name = "Коллекционер", Description = "Соберите 10 предметов" });

            system.UnlockAchievement(1);
            Console.WriteLine(system.GetProgress()); // "Достижения: 1/2"


            Leaderboard leaderboard = new Leaderboard();
            leaderboard.AddScore("Иван", 1500);
            leaderboard.AddScore("Мария", 2000);
            leaderboard.AddScore("Петр", 1200);

            var top3 = leaderboard.GetTopPlayers(3);
            // Должен вернуть: Мария (2000), Иван (1500), Петр (1200)

            Console.WriteLine(leaderboard.GetPlayerRank("Мария")); // 1
            Console.WriteLine(leaderboard.GetAverageScore()); // 1566.67

        }
    }
}
