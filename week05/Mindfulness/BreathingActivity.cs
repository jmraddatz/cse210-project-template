using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing Activity";
        _description = "This activity is a guided breathing exercise intended to help you relax and calm your mind.";
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("Get Ready...");
        ShowSpinner(5);
        Console.WriteLine();

        DateTime start = DateTime.Now;
        DateTime end = start.AddSeconds(_duration);

        while (DateTime.Now < end)
        {
            Console.Write("Breathe in....");
            ShowCountDown(5);
            Console.WriteLine();

            Console.Write("Breathe out...");
            ShowCountDown(6);
            Console.WriteLine();
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}