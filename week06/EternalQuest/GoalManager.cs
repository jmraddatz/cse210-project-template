using System;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        int menuItem = 0;

        while (menuItem != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            menuItem = int.Parse(Console.ReadLine());
            Console.WriteLine();

            if (menuItem == 1)
            {
                CreateGoal();
            }
            else if (menuItem == 2)
            {
                ListGoalDetails();
            }
            else if (menuItem == 3)
            {
                SaveGoals();
            }
            else if (menuItem == 4)
            {
                LoadGoals();
            }
            else if (menuItem == 5)
            {
                RecordEvent();
            }

            Console.WriteLine();
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points");

        Rank rank = new Rank(_score);
        rank.DisplayRankInfo();
    }

    public void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available.");
            return;
        }

        Console.WriteLine("The goals are: ");
        for (int i = 0; i < _goals.Count; i++)
        {
            Goal goal = _goals[i];
            Console.WriteLine($"{i + 1}. {goal.GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available.");
            return;
        }

        Console.WriteLine("The goals are: ");
        for (int i = 0; i < _goals.Count; i++)
        {
            Goal goal = _goals[i];
            Console.WriteLine($"{i + 1}. {goal.GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are: ");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal do you wish to create? ");
        int goalType = int.Parse(Console.ReadLine());

        Console.Write("What is the goal name? ");
        string goalName = Console.ReadLine();

        Console.Write("What is the goal description? ");
        string goalDescription = Console.ReadLine();

        Console.Write("How many points do you want this goal to be worth? ");
        int goalPoints = int.Parse(Console.ReadLine());

        if (goalType == 3)
        {
            Console.Write("How many times do you want to do this? ");
            int goalTarget = int.Parse(Console.ReadLine());

            Console.Write("How many bonus points do you want add when this goal is completed? ");
            int goalBonus = int.Parse(Console.ReadLine());

            int goalAmount = 0;

            Goal goal = new ChecklistGoal(goalName, goalDescription, goalPoints, goalAmount, goalTarget, goalBonus);
            _goals.Add(goal);
        }
        else if (goalType == 2)
        {
            Goal goal = new EternalGoal(goalName, goalDescription, goalPoints);
            _goals.Add(goal);
        }
        else if (goalType == 1)
        {
            Goal goal = new SimpleGoal(goalName, goalDescription, goalPoints, false);
            _goals.Add(goal);
        }
        else
        {
            Console.WriteLine("Invalid selection");
        }
    }

    public void RecordEvent()
    {
        int pointsEarned = 0;

        ListGoalNames();
        Console.Write("Which goal would you like to update? ");
        int goal = int.Parse(Console.ReadLine());

        Goal selectedGoal = _goals[goal - 1];

        bool wasComplete = selectedGoal.IsComplete();
        selectedGoal.RecordEvent();
        bool isComplete = selectedGoal.IsComplete();

        if (isComplete)
        {
            if (wasComplete)
            {
                Console.WriteLine($"{selectedGoal} was already completed.");
            }

            else
            {
                pointsEarned += selectedGoal.GetPoints();

                if (selectedGoal is ChecklistGoal bonus)
                {
                    pointsEarned += bonus.GetBonus();
                }
            }
        }
        else
        {
            pointsEarned += selectedGoal.GetPoints();
        }

        _score += pointsEarned;
        Console.WriteLine($"You earned {pointsEarned} points!");
        Console.WriteLine($"You now have {_score} points.");

    }

    public void SaveGoals()
    {
        Console.Write("What is the file name? ");
        string goalFile = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(goalFile))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the file name? ");
        string goalFile = Console.ReadLine();

        string[] goals = System.IO.File.ReadAllLines(goalFile);
        _goals.Clear();

        _score = int.Parse(goals[0]);

        for (int i = 1; i < goals.Length; i++)
        {
            string[] parts = goals[i].Split('|');

            string type = parts[0];
            string name = parts[1];
            string description = parts[2];
            string points = parts[3];
            int numpoints = int.Parse(points);

            if (type == "SimpleGoal")
            {
                bool complete = bool.Parse(parts[4]);
                Goal goal = new SimpleGoal(name, description, numpoints, complete);
                _goals.Add(goal);

            }
            else if (type == "EternalGoal")
            {
                Goal goal = new EternalGoal(name, description, numpoints);
                _goals.Add(goal);

            }
            else if (type == "ChecklistGoal")
            {
                int bonus = int.Parse(parts[4]);
                int target = int.Parse(parts[5]);
                int amount = int.Parse(parts[6]);
                Goal goal = new ChecklistGoal(name, description, numpoints, amount, target, bonus);
                _goals.Add(goal);
            }
        }
    }
}