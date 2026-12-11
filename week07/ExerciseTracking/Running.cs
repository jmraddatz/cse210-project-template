using System;

public class Running : Activity
{
    private double _distance;

    public Running(string date, int minutes, double distance) : base(date, minutes)
    {
        _distance = distance;
    }


    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        double minutes = GetMinutes();
        return _distance / (minutes / 60);
    }

    public override double GetPace()
    {
        return GetMinutes() / _distance;
    }
}