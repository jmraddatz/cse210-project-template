// Added a class to determine and display the rank the user has 
// acheived based on the amount of points they have earned by 
// completing goals. It displays the current rank and the points 
// needed to achieve the next rank whenever the menu is displayed.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}