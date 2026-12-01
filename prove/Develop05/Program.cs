using System;

// Exceeding requirements:
// I added a fourth kind of goal called a NegativeGoal. It is for a bad habit you are
// trying to stop (like "Skipped scripture study" or "Stayed up past midnight").
// Each time you record it, you LOSE points instead of earning them. It is shown in the
// goal list with [!] and how many times you slipped up, and it is saved and loaded
// like the other goals. It works because NegativeGoal overrides RecordEvent,
// IsComplete, GetDetailsString, and GetStringRepresentation, so GoalManager did not
// need any special code to record it.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
