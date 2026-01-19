using System;
using System.Collections.Generic;

using System.Text;
using System.Threading.Tasks;

namespace Ex_1
{
    public class Achievement
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsUnlocked { get; set; }
    }

    public class AchievementSystem
    {
        private readonly List<Achievement> _achievements;

        public AchievementSystem()
        {
            _achievements = new List<Achievement>();
        }

        public void AddAchievement(Achievement achievement)
        {
            if (achievement == null)
            {
                throw new ArgumentNullException(nameof(achievement));
            }

            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].Id == achievement.Id)
                {
                    throw new ArgumentException($"Ачивмент с Id={achievement.Id} уже существует.", nameof(achievement));
                }
            }

            _achievements.Add(achievement);
        }

        public bool UnlockAchievement(int achievementId)
        {
            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].Id == achievementId)
                {
                    _achievements[i].IsUnlocked = true;
                    return true;
                }
            }

            return false;
        }

        public Achievement GetAchievement(int achievementId)
        {
            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].Id == achievementId)
                {
                    return _achievements[i];
                }
            }

            return null;
        }

        public int GetUnlockedCount()
        {
            int count = 0;
            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].IsUnlocked)
                {
                    count++;
                }
            }
            return count;
        }

        public List<Achievement> GetAllUnlocked()
        {
            List<Achievement> result = new List<Achievement>();
            for (int i = 0; i < _achievements.Count; i++)
            {
                if (_achievements[i].IsUnlocked)
                {
                    result.Add(_achievements[i]);
                }
            }
            return result;
        }

        public string GetProgress()
        {
            int unlocked = GetUnlockedCount();
            int total = _achievements.Count;
            return $"Достижения: {unlocked}/{total}";
        }
    }
}
