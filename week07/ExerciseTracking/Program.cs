
using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Create activities
        Running running = new Running(
            new DateTime(2022, 11, 3), 30, 3.0);

        Cycling cycling = new Cycling(
            new DateTime(2022, 11, 3), 30, 12.0);

        Swimming swimming = new Swimming(
            new DateTime(2022, 11, 3), 30, 40);

        // Store all activities in one list
        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display activity summaries
        Console.WriteLine("FITNESS ACTIVITY TRACKER");
        Console.WriteLine("------------------------");

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
