using System;
using System.Collections.Generic;
using System.IO;
// 1. Levels: every 1000 points raises your level. Each level has a title
//    (Seeker, Disciple, Pilgrim, Faithful, Ninja Unicorn).
// 2. Level-up alerts: the program announces when you reach a new level.
// 3. Checklist bonuses: checklist goals award a bonus on the final completion.
// 4. Save/load keeps the score, every goal, and checklist progress.
// 5. Negative goals: bad habits subtract points. The score never drops below zero.
// 6. Eternal goals: these are never complete, but they can be recorded for points. Polymorphism: goal declears abstract RecordEvent, Iscomplete,GetDetailsString, and GetsStringRepresentation. Each derived Class Overrides them, and stores every goal in one List<Goal>.
public class Program
{
    private static int _score = 0;
    private static List<Goal> _goals = new List<Goal>();
    private static string _saveFile = "goals.txt";
    private static string[] _titles = { "Seeker", "Disciple", "Pilgrim", "Faithful", "Ninja Unicorn" };

    public static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points.  Level {GetLevel()}: {GetTitle()}");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Record Event");
            Console.WriteLine("  4. Save Goals");
            Console.WriteLine("  5. Load Goals");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    RecordEvent();
                    break;
                case "4":
                    SaveGoals();
                    break;
                case "5":
                    LoadGoals();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private static int GetLevel()
    {
        return _score / 1000 + 1;
    }

    private static string GetTitle()
    {
        int index = Math.Min(GetLevel() - 1, _titles.Length - 1);
        return _titles[index];
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a whole number.");
        }
    }

    private static void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        if (type == "1")
        {
            int points = ReadInt("What is the amount of points associated with this goal? ");
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            int points = ReadInt("What is the amount of points associated with this goal? ");
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            int points = ReadInt("How many points for each time you complete it? ");
            int target = ReadInt("How many times does it need to be completed for a bonus? ");
            int bonus = ReadInt("What is the bonus for finishing it? ");
            _goals.Add(new ChecklistGoal(name, description, points, bonus, target));
        }
        else if (type == "4")
        {
            int points = ReadInt("How many points does this habit cost? ");
            _goals.Add(new NegativeGoal(name, description, points));
        }
        else
        {
            Console.WriteLine("That is not a valid goal type.");
        }
    }

    private static void ListGoals()
    {
        Console.WriteLine();
        Console.WriteLine("Your goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("  (no goals yet)");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private static void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first.");
            return;
        }

        ListGoals();
        int choice = ReadInt("Which goal did you accomplish? ");

        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("That goal number does not exist.");
            return;
        }

        int levelBefore = GetLevel();
        int earned = _goals[choice - 1].RecordEvent();
        _score += earned;

        if (_score < 0)
        {
            _score = 0;
        }

        if (earned < 0)
        {
            Console.WriteLine($"Ouch! That cost you {-earned} points.");
        }
        else
        {
            Console.WriteLine($"Congratulations! You earned {earned} points!");
        }

        if (GetLevel() > levelBefore)
        {
            Console.WriteLine($"*** LEVEL UP! You are now level {GetLevel()}: {GetTitle()} ***");
        }
    }

    private static void SaveGoals()
    {
        List<string> lines = new List<string>();
        lines.Add(_score.ToString());

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        File.WriteAllLines(_saveFile, lines);
        Console.WriteLine("Goals saved.");
    }

    private static void LoadGoals()
    {
        if (!File.Exists(_saveFile))
        {
            Console.WriteLine("No save file found.");
            return;
        }

        string[] lines = File.ReadAllLines(_saveFile);
        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            Goal goal = ParseGoal(lines[i]);
            if (goal != null)
            {
                _goals.Add(goal);
            }
        }

        Console.WriteLine("Goals loaded.");
    }

    private static Goal ParseGoal(string line)
    {
        string[] parts = line.Split('|');

        switch (parts[0])
        {
            case "SimpleGoal":
                return new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), bool.Parse(parts[4]));
            case "EternalGoal":
                return new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
            case "ChecklistGoal":
                return new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]),
                    int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]));
            case "NegativeGoal":
                return new NegativeGoal(parts[1], parts[2], int.Parse(parts[3]));
            default:
                return null;
        }
    }
}