using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectionCount = 0;
        int listingCount = 0;
        int totalSeconds = 0;
        
        // 1. Activity Tracking:
        // The program tracks completed activities and how many times the user completes
        // each mindfulness activity.
        //
        // 2. Total Practice Time:
        // The program calculates and records the total time
        // spent performing mindfulness activities.
        //
        // 3. Session Summary:
        // The program provides a summary showing the number
        // of breathing, reflection, and listing activities completed.
        //
        // 4. Random Reflection Questions:
        // Reflection questions are randomly selected without
        // repeating until all available questions have been used.
        //
        // 5. Random Activity Prompts:
        // The program selects random prompts to make each
        // mindfulness session more interesting.

        Console.WriteLine("Welcome to the Mindfulness Program!");
        bool running = true;

        while (running)
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View session summary");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine() ?? "";

            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;
                case "2":
                    activity = new ReflectionActivity();
                    break;
                case "3":
                    activity = new ListingActivity();
                    break;
                case "4":
                    DisplaySummary(breathingCount, reflectionCount, listingCount, totalSeconds);
                    continue;
                case "5":
                    running = false;
                    continue;
                default:
                    Console.WriteLine("Please enter a valid menu option.");
                    continue;
            }

            activity.Run();

            if (activity.WasCompleted)
            {
                totalSeconds += activity.Duration;
                if (choice == "1") breathingCount++;
                if (choice == "2") reflectionCount++;
                if (choice == "3") listingCount++;
            }
        }

        Console.WriteLine("\nThank you for taking time to care for your well-being.");
        DisplaySummary(breathingCount, reflectionCount, listingCount, totalSeconds);
    }

    static void DisplaySummary(int breathing, int reflection, int listing, int totalSeconds)
    {
        Console.WriteLine("\n----- MINDFULNESS SESSION SUMMARY -----");
        Console.WriteLine($"Breathing activities completed: {breathing}");
        Console.WriteLine($"Reflection activities completed: {reflection}");
        Console.WriteLine($"Listing activities completed: {listing}");
        Console.WriteLine($"Total activities completed: {breathing + reflection + listing}");
        Console.WriteLine($"Total practice time: {totalSeconds} seconds");
        Console.WriteLine("---------------------------------------");
    }
}
