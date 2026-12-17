using System;

class Program
{
    static void Main(string[] args)
    {
        Lecture lecture = new Lecture("Intro to Space", "A talk about the planets and stars.", "Jan 15, 2027", "7:00 PM",
            new Address("525 S Center St", "Rexburg", "ID", "USA"), "Dr. Sarah Lee", 100);

        Reception reception = new Reception("Business Mixer", "Meet local business owners.", "Feb 3, 2027", "6:30 PM",
            new Address("200 Main St", "Idaho Falls", "ID", "USA"), "rsvp@mixer.com");

        OutdoorGathering gathering = new OutdoorGathering("Summer Picnic", "Food, games, and fun at the park.", "Jun 20, 2027", "12:00 PM",
            new Address("10 Park Ave", "Boise", "ID", "USA"), "Sunny and 80 degrees");

        List<Event> events = new List<Event>();
        events.Add(lecture);
        events.Add(reception);
        events.Add(gathering);

        foreach (Event e in events)
        {
            Console.WriteLine("Standard Details:");
            Console.WriteLine(e.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("Full Details:");
            Console.WriteLine(e.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("Short Description:");
            Console.WriteLine(e.GetShortDescription());
            Console.WriteLine("----------------------------------");
        }
    }
}
