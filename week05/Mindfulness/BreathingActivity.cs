using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        StartActivity();

        DateTime startTime = DateTime.Now;
        bool breatheIn = true;

        while (RemainingSeconds(startTime) > 0)
        {
            int seconds = Math.Min(4, RemainingSeconds(startTime));
            if (seconds <= 0) break;

            Console.WriteLine(breatheIn ? "\nBreathe in..." : "\nBreathe out...");
            ShowCountDown(seconds);
            breatheIn = !breatheIn;
        }

        EndActivity();
    }
}
