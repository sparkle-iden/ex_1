using System;

public class ExperienceSystem
{
    public int CurrentExp { get; private set; }
    public int CurrentLevel { get; private set; }
    public int ExpToNextLevel { get; private set; }

    public ExperienceSystem()
    {
        CurrentLevel = 1;
        CurrentExp = 0;
        ExpToNextLevel = CalculateExpForLevel(CurrentLevel);
    }

    private int CalculateExpForLevel(int level)
    {
        return 100 * level * level;
    }

    public void AddExperience(int exp)
    {
        if (exp < 0)
        {
            throw new ArgumentException("Нельзя добавлять отрицательное количество опыта.", nameof(exp));
        }

        if (exp == 0)
        {
            return;
        }

        long newExp = (long)CurrentExp + exp;
        while (newExp >= ExpToNextLevel)
        {
            newExp -= ExpToNextLevel;
            CurrentLevel++;
            ExpToNextLevel = CalculateExpForLevel(CurrentLevel);
        }

        CurrentExp = (int)newExp;
    }

    public string GetProgress()
    {
        return $"Уровень {CurrentLevel}: {CurrentExp}/{ExpToNextLevel} XP";
    }
}