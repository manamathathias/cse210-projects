using System;
using System.Threading;

public abstract class Activity
{
    private string _activityName;
    private string _description;
    private int _duration;
    private bool _wasCompleted;

    protected string ActivityName { get { return _activityName; } }
    protected string Description { get { return _description; } }
    public int Duration { get { return _duration; } }
    public bool WasCompleted { get { return _wasCompleted; } }

    protected Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
        _duration = 0;
        _wasCompleted = false;
    }

    public abstract void Run();

    protected void StartActivity()
    {
        Console.Clear();
        Console.WriteLine($"\nWelcome to the {_activityName}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int seconds) && seconds > 0)
            {
                _duration = seconds;
                break;
            }
            Console.WriteLine("Please enter a whole number greater than zero.");
        }

        Console.WriteLine("\nGet ready...");
        ShowSpinner(3);
    }

    protected void EndActivity()
    {
        _wasCompleted = true;
        Console.WriteLine("\nWell done!!");
        ShowSpinner(2);
        Console.WriteLine($"\nYou have completed the {_activityName} for {_duration} seconds.");
        ShowSpinner(3);
    }

    protected void ShowSpinner(int seconds)
    {
        string[] symbols = { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(symbols[index % symbols.Length]);
            Thread.Sleep(150);
            Console.Write("\b \b");
            index++;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write(remaining);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    protected int RemainingSeconds(DateTime startTime)
    {
        double elapsed = (DateTime.Now - startTime).TotalSeconds;
        return Math.Max(0, _duration - (int)Math.Floor(elapsed));
    }
}
