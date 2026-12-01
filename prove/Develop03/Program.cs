using System;

// Exceeding requirements:
// 1. The program has a small library of scriptures (ScriptureLibrary class) and
//    picks one at random each time it runs, so the user can practice different passages.
// 2. Scripture.HideRandomWords only picks words that are not already hidden,
//    so every time the user presses Enter, new words disappear.
class Program
{
    static void Main(string[] args)
    {
        ScriptureLibrary library = new ScriptureLibrary();
        Scripture scripture = library.GetRandomScripture();

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine("All of the words are hidden. Great job!");
                running = false;
            }
            else
            {
                Console.Write("Press enter to continue or type 'quit' to finish: ");
                string input = Console.ReadLine();

                if (input == null || input.ToLower() == "quit")
                {
                    running = false;
                }
                else
                {
                    scripture.HideRandomWords(3);
                }
            }
        }
    }
}
