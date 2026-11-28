using System;
using System.Collections.Generic;
using System.IO;

// Exceeding Requirements:
// 1. Non-repeating random selection: ReflectingActivity and ListingActivity track unused
//    prompts and questions so none are repeated until all items in the list have been used
//    during the session, then automatically refill.
// 2. Session activity log: The program records each completed activity and its duration in
//    a local log file (mindfulness_log.txt) and displays a summary option from the main menu.

class Program
{
    private static string _logFilePath = "mindfulness_log.txt";

    static void Main(string[] args)
    {
        Dictionary<string, int> sessionCounts = new Dictionary<string, int>
        {
            { "Breathing", 0 },
            { "Reflecting", 0 },
            { "Listing", 0 }
        };

        string choice = "";
        while (choice != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                sessionCounts["Breathing"]++;
                LogActivity("Breathing", breathing.GetDuration());
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                sessionCounts["Reflecting"]++;
                LogActivity("Reflecting", reflecting.GetDuration());
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                sessionCounts["Listing"]++;
                LogActivity("Listing", listing.GetDuration());
            }
            else if (choice == "4")
            {
                DisplayLog(sessionCounts);
            }
            else if (choice == "5")
            {
                Console.WriteLine("Goodbye! Have a peaceful day.");
            }
        }
    }

    private static void LogActivity(string activityName, int durationSeconds)
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {activityName} | {durationSeconds}s";
        File.AppendAllLines(_logFilePath, new List<string> { entry });
    }

    private static void DisplayLog(Dictionary<string, int> sessionCounts)
    {
        Console.Clear();
        Console.WriteLine("Current Session Summary:");
        foreach (KeyValuePair<string, int> pair in sessionCounts)
        {
            Console.WriteLine($"  - {pair.Key}: {pair.Value} completed");
        }

        Console.WriteLine();
        Console.WriteLine("Saved History Log:");
        if (File.Exists(_logFilePath))
        {
            string[] lines = File.ReadAllLines(_logFilePath);
            if (lines.Length == 0)
            {
                Console.WriteLine("  No entries yet.");
            }
            else
            {
                foreach (string line in lines)
                {
                    Console.WriteLine($"  {line}");
                }
            }
        }
        else
        {
            Console.WriteLine("  No log file found yet.");
        }

        Console.WriteLine();
        Console.Write("Press enter to return to the menu...");
        Console.ReadLine();
    }
}