
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list of activities
        List<Activity> activities = new List<Activity>();

        // Create a running activity
        Running running = new Running("03 Nov 2026", 30, 3.0);

        // Create a cycling activity
        Cycling cycling = new Cycling("04 Nov 2026", 45, 12.0);

        // Create a swimming activity
        Swimming swimming = new Swimming("05 Nov 2026", 40, 40);

        // Add activities to the list
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the summary for each activity
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
