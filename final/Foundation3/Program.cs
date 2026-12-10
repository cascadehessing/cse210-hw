
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address lectureAddress = new Address(
            "123 College Avenue",
            "Rexburg",
            "Idaho",
            "USA"
        );

        Address receptionAddress = new Address(
            "456 Main Street",
            "Salt Lake City",
            "Utah",
            "USA"
        );

        Address outdoorAddress = new Address(
            "789 Park Road",
            "Boise",
            "Idaho",
            "USA"
        );

        // Create a lecture
        Lecture lecture = new Lecture(
            "Business Leadership Lecture",
            "Learn important leadership skills from an experienced business professional.",
            "January 15, 2027",
            "10:00 AM",
            lectureAddress,
            "John Anderson",
            100
        );

        // Create a reception
        Reception reception = new Reception(
            "Company Networking Reception",
            "Meet professionals and build valuable business connections.",
            "January 20, 2027",
            "6:00 PM",
            receptionAddress,
            "rsvp@company.com"
        );

        // Create an outdoor gathering
        OutdoorGathering outdoor = new OutdoorGathering(
            "Summer Community Picnic",
            "Join us for food, games, and fun with the community.",
            "June 10, 2027",
            "12:00 PM",
            outdoorAddress,
            "Sunny with a high of 78 degrees."
        );

        // Put all events into a list
        List<Event> events = new List<Event>();

        events.Add(lecture);
        events.Add(reception);
        events.Add(outdoor);

        // Display marketing messages for each event
        foreach (Event eventItem in events)
        {
            Console.WriteLine("================================");
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(eventItem.GetStandardDetails());

            Console.WriteLine("\nFULL DETAILS");
            Console.WriteLine(eventItem.GetFullDetails());

            Console.WriteLine("\nSHORT DESCRIPTION");
            Console.WriteLine(eventItem.GetShortDescription());

            Console.WriteLine("================================\n");
        }
    }
}
