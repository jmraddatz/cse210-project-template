using System;

public abstract class Activity
{
    private string _date;
    private int _time;


    public Activity(string date, int minutes)
    {
        _date = date;
        _time = minutes;
    }

    public int GetMinutes()
    {
        return _time;
    }
    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public virtual string GetSummary()
    {
        return $"{_date} {GetType().Name} ({_time} min) - Distance {GetDistance()} miles, Speed {GetSpeed():0.0} mph, Pace: {GetPace():0.0} min per mile\n";
    }
}