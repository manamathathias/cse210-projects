using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private static readonly Random _random = new Random();

    public ReflectionActivity()
        : base("Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };
    }

    public override void Run()
    {
        StartActivity();

        string prompt = TakeRandomItem(_prompts);
        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine($"--- {prompt} ---");
        Console.WriteLine("\nWhen you have something in mind, consider each question:");

        DateTime startTime = DateTime.Now;
        List<string> availableQuestions = new List<string>(_questions);

        while (RemainingSeconds(startTime) > 0)
        {
            if (availableQuestions.Count == 0)
                availableQuestions = new List<string>(_questions);

            string question = TakeRandomItem(availableQuestions);
            Console.WriteLine($"\n> {question}");
            int pause = Math.Min(5, RemainingSeconds(startTime));
            if (pause > 0) ShowSpinner(pause);
        }

        EndActivity();
    }

    private string TakeRandomItem(List<string> items)
    {
        int index = _random.Next(items.Count);
        string selected = items[index];
        items.RemoveAt(index);
        return selected;
    }
}
