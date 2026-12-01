using System;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;
    private List<string> _responses;

    public ListingActivity()
    {
        _prompts = new List<string>();
        _responses = new List<string>();
        _count = 0;

        _name = "Listing Activity";
        _description = "This activity will provide you with a prompt and then you will answer the prompt as many times as you can within a certain amount of time.";

        _prompts.Add("What goals do you have?");
        _prompts.Add("Who do you look up to?");
        _prompts.Add("What are you grateful for?");
        _prompts.Add("What are some things you like to do?");
        _prompts.Add("What have you eaten so far this week?");
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt: ");
        GetRandomPrompt();
        Console.Write("Starting in: ");
        ShowCountDown(5);
        Console.WriteLine();

        GetListFromUser();
        Console.WriteLine($"You listed {_count} items!");
        ShowSpinner(3);

        DisplayEndingMessage();
    }

    public void GetRandomPrompt()
    {
        Random number = new Random();
        int p = number.Next(_prompts.Count);
        string prompt = _prompts[p];
        Console.WriteLine($"---- {prompt} ----");
    }

    public List<string> GetListFromUser()
    {
        _responses = [];
        _count = 0;
        DateTime start = DateTime.Now;
        DateTime end = start.AddSeconds(_duration);

        while (DateTime.Now < end)
        {
            Console.Write("> ");
            string newResponse = Console.ReadLine();
            _responses.Add(newResponse);

            _count++;
        }

        return _responses;
    }

    // Extra function
    public void DisplayUserList()
    {
        if (_responses.Count == 0)
        {
            Console.WriteLine("Sorry, the list is empty.");
        }

        else
        {
            foreach (string item in _responses)
            {
                Console.WriteLine(item);
            }
        }
    }
}