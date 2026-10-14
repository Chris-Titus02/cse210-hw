using System.Text.Json;

// Beyond the core requirements, journal files use JSON to preserve punctuation and line breaks,
// and prompts do not repeat until the full prompt list has been used.
class Program
{
    private static readonly Journal Journal = new();
    private static readonly PromptGenerator PromptGenerator = new();

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            ShowMenu();
            Console.Write("What would you like to do? ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    WriteEntry();
                    break;
                case "2":
                    Journal.Display();
                    break;
                case "3":
                    LoadJournal();
                    break;
                case "4":
                    SaveJournal();
                    break;
                case "5":
                    running = false;
                    break;
                case null:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 5.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("Welcome to the Journal Program");
        Console.WriteLine("Please select one of the following choices:");
        Console.WriteLine("1. Write");
        Console.WriteLine("2. Display");
        Console.WriteLine("3. Load");
        Console.WriteLine("4. Save");
        Console.WriteLine("5. Quit");
    }

    private static void WriteEntry()
    {
        string prompt = PromptGenerator.GetRandomPrompt();
        Console.WriteLine(prompt);
        Console.Write("> ");
        string response = Console.ReadLine();

        if (response == null)
        {
            Console.WriteLine("\nNo response was recorded.");
            return;
        }

        Journal.AddEntry(new Entry(
            DateTime.Now.ToString("yyyy-MM-dd"),
            prompt,
            response));
        Console.WriteLine("Your entry has been added.\n");
    }

    private static void SaveJournal()
    {
        Console.Write("Enter a filename to save the journal: ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("A filename is required.\n");
            return;
        }

        try
        {
            Journal.Save(filename);
            Console.WriteLine($"Journal saved to {filename}.\n");
        }
        catch (Exception exception) when (
            exception is IOException
            || exception is UnauthorizedAccessException
            || exception is ArgumentException
            || exception is NotSupportedException)
        {
            Console.WriteLine($"Could not save the journal: {exception.Message}\n");
        }
    }

    private static void LoadJournal()
    {
        Console.Write("Enter a filename to load the journal: ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("A filename is required.\n");
            return;
        }

        try
        {
            Journal.Load(filename);
            Console.WriteLine($"Journal loaded from {filename}.\n");
        }
        catch (Exception exception) when (
            exception is IOException
            || exception is UnauthorizedAccessException
            || exception is ArgumentException
            || exception is NotSupportedException
            || exception is JsonException
            || exception is InvalidDataException)
        {
            Console.WriteLine($"Could not load the journal: {exception.Message}\n");
        }
    }
}
