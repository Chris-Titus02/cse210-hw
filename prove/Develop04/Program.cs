using System;

// Exceeding requirements: the program keeps an activity log for the session.
// It counts how many times each activity was completed and the total number of
// seconds spent, then shows that summary when the user quits.
class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        int totalSeconds = 0;

        string choice = "";

        while (choice != "4")
        {
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                breathing.Run();
                breathingCount++;
                totalSeconds += breathing.GetDuration();
            }
            else if (choice == "2")
            {
                reflecting.Run();
                reflectingCount++;
                totalSeconds += reflecting.GetDuration();
            }
            else if (choice == "3")
            {
                listing.Run();
                listingCount++;
                totalSeconds += listing.GetDuration();
            }
            else if (choice == "4" || choice == null)
            {
                choice = "4";
            }
            else
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Activity Log for this session:");
        Console.WriteLine($"  {breathing.GetName()}: {breathingCount} time(s)");
        Console.WriteLine($"  {reflecting.GetName()}: {reflectingCount} time(s)");
        Console.WriteLine($"  {listing.GetName()}: {listingCount} time(s)");
        Console.WriteLine($"  Total time spent: {totalSeconds} seconds");
        Console.WriteLine("Goodbye!");
    }
}
