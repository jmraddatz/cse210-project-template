using System;

public class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50.0 / 1000 * 0.62;
    }

    public override double GetSpeed()
    {
        double minutes = GetMinutes();
        return GetDistance() / minutes * 60;
    }

    public override double GetPace()
    {
        double minutes = GetMinutes();
        return minutes / GetDistance();
    }
}