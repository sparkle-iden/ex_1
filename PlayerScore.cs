using System;
using System.Collections.Generic;
public class PlayerScore
{
    public string PlayerName { get; set; }
    public int Score { get; set; }
}

public class Leaderboard
{
    private readonly List<PlayerScore> _scores;

    public Leaderboard()
    {
        _scores = new List<PlayerScore>();
    }

    public void AddScore(string playerName, int score)
    {
        if (string.IsNullOrEmpty(playerName))
        {
            throw new ArgumentException("Имя игрока не может быть пустым.", nameof(playerName));
        }

        for (int i = 0; i < _scores.Count; i++)
        {
            if (_scores[i].PlayerName == playerName)
            {
                if (score > _scores[i].Score)
                {
                    _scores[i].Score = score;
                }
                SortDescending();
                return;
            }
        }

        _scores.Add(new PlayerScore { PlayerName = playerName, Score = score });
        SortDescending();
    }

    public List<PlayerScore> GetTopPlayers(int count)
    {
        List<PlayerScore> result = new List<PlayerScore>();

        if (count <= 0)
        {
            return result;
        }

        SortDescending();

        int take = count;
        if (take > _scores.Count)
        {
            take = _scores.Count;
        }

        for (int i = 0; i < take; i++)
        {
            result.Add(_scores[i]);
        }

        return result;
    }

    public int GetPlayerRank(string playerName)
    {
        if (string.IsNullOrEmpty(playerName))
        {
            return -1;
        }

        SortDescending();

        for (int i = 0; i < _scores.Count; i++)
        {
            if (_scores[i].PlayerName == playerName)
            {
                return i + 1; 
            }
        }

        return -1;
    }

    public double GetAverageScore()
    {
        if (_scores.Count == 0)
        {
            return 0.0;
        }

        long sum = 0;
        for (int i = 0; i < _scores.Count; i++)
        {
            sum += _scores[i].Score;
        }

        double avg = (double)sum / _scores.Count;
        return Math.Round(avg, 2);
    }

    private void SortDescending()
    {
        _scores.Sort((a, b) => b.Score.CompareTo(a.Score));
    }
}
