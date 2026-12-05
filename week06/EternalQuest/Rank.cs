using System;

public class Rank
{
    private string _rank;
    private int _score;
    private string _nextRank;
    private int _pointsToNextRank;

    public Rank(int score)
    {
        _score = score;
    }
    public void DetermineRank()
    {
        if (_score >= 17000)
        {
            _rank = "Grand Master";
        }
        else if (_score >= 8500)
        {
            _rank = "Master";
            _nextRank = "Grand Master";
            _pointsToNextRank = 17000 - _score;
        }
        else if (_score >= 4000)
        {
            _rank = "Expert";
            _nextRank = "Master";
            _pointsToNextRank = 8500 - _score;
        }
        else if (_score >= 1500)
        {
            _rank = "Rookie";
            _nextRank = "Expert";
            _pointsToNextRank = 4000 - _score;
        }
        else if (_score >= 500)
        {
            _rank = "Apprentice";
            _nextRank = "Rookie";
            _pointsToNextRank = 1500 - _score;
        }
        else if (_score < 500)
        {
            _rank = "Foundling";
            _nextRank = "Apprentice";
            _pointsToNextRank = 500 - _score;
        }
    }

    public void DisplayRankInfo()
    {
        DetermineRank();
        Console.WriteLine($"Current Rank: {_rank}");
        if (_rank == "Grand Master")
        {
            Console.WriteLine("This is the highest rank");
        }
        else
        {
            Console.WriteLine($"{_pointsToNextRank} points to {_nextRank}");
        }
    }
}