using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private static readonly Random _random = new Random();

    public ListingActivity()
        : base("Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public override void Run()
    {
        StartActivity();

        int promptIndex = _random.Next(_prompts.Count);
        string prompt = _prompts[promptIndex];
        _prompts.RemoveAt(promptIndex);

        Console.WriteLine("\nList as many responses as you can to the following prompt:");
        Console.WriteLine($"--- {prompt} ---");
        Console.WriteLine("\nYou may begin thinking about the prompt...");
        ShowCountDown(5);

        Console.WriteLine("\nStart listing items. Press ENTER after each item.");
        Console.WriteLine("The activity will finish when the time is up.");
        List<string> entries = new List<string>();
        StringBuilder currentEntry = new StringBuilder();
        Stopwatch timer = Stopwatch.StartNew();
        DateTime nextUpdate = DateTime.Now;

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            int remaining = Duration - (int)timer.Elapsed.TotalSeconds;

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    string entry = currentEntry.ToString().Trim();
                    if (entry.Length > 0)
                    {
                        entries.Add(entry);
                        Console.WriteLine($"\n{entries.Count}. {entry}");
                    }
                    currentEntry.Clear();
                    Console.Write("> ");
                }
                else if (key.Key == ConsoleKey.Backspace && currentEntry.Length > 0)
                {
                    currentEntry.Length--;
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentEntry.Append(key.KeyChar);
                    Console.Write(key.KeyChar);
                }
            }

            if (DateTime.Now >= nextUpdate)
            {
                Console.Write($"\rTime remaining: {remaining} seconds   ");
                nextUpdate = DateTime.Now.AddSeconds(1);
            }

            Thread.Sleep(50);
        }

        timer.Stop();
        string finalEntry = currentEntry.ToString().Trim();
        if (finalEntry.Length > 0)
            entries.Add(finalEntry);

        Console.WriteLine("\n\nTime is up!");
        Console.WriteLine($"You listed {entries.Count} item(s).");
        EndActivity();
    }
}
