using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        Running running = new Running("03 Nov 2022", 30, 3);
        Cycling cycling = new Cycling("07 August 2026", 32, 12);
        Swimming swimming = new Swimming("14 May 2025", 28, 10);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}