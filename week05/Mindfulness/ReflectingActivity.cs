using System;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectingActivity()
    {
        _prompts = new List<string>();
        _questions = new List<string>();

        _name = "Reflecting Activity";
        _description = "This activity will help you to ponder on an experience you have had and then answer some questions to reflect on it.";

        _prompts.Add("When was a time when you helped someone else?");
        _prompts.Add("When were you able to accomplish something you didn't think was possible?");
        _prompts.Add("When has one of your fears prevented you from doing what you wanted to do?");
        _prompts.Add("What is one miracle you have seen?");
        _prompts.Add("When have you been able to stand up for something you know to be true?");

        _questions.Add("What did you learn from this experience?");
        _questions.Add("How were you changed by this experience?");
        _questions.Add("How were you able to accept what happened?");
        _questions.Add("What have you done since then to apply what you've learned?");
        _questions.Add("What have you done to make this experience mean something today?");

    }

    public void Run()
    {
        DisplayStartingMessage();

        DisplayPrompt();

        DisplayQuestions();

        DisplayEndingMessage();

    }

    public string GetRandomPrompt()
    {
        Random number = new Random();
        int p = number.Next(_prompts.Count);
        string prompt = _prompts[p];
        return prompt;
    }

    public string GetRandomQuestion()
    {
        Random number = new Random();
        int q = number.Next(_questions.Count);
        string question = _questions[q];
        return question;
    }

    public void DisplayPrompt()
    {
        Console.WriteLine("Consider the following prompt: \n");
        string newPrompt = GetRandomPrompt();
        Console.WriteLine($"---- {newPrompt} -----\n");
        Console.Write("When you are ready, press any key to continue. ");
        Console.ReadKey();
    }

    public void DisplayQuestions()
    {
        Console.WriteLine("Now ponder about and answer the following questions in relation to your experience.");
        Console.WriteLine("Starting in: ");
        ShowCountDown(5);

        DateTime start = DateTime.Now;
        DateTime end = start.AddSeconds(_duration);

        while (DateTime.Now < end)
        {
            string newQuestion = GetRandomQuestion();
            Console.Write($"> {newQuestion} ");
            ShowSpinner(15);
            Console.WriteLine();
        }
    }
}