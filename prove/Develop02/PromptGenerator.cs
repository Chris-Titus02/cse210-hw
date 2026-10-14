class PromptGenerator
{
    private readonly string[] _prompts =
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What is something new I learned today?",
        "What small act of kindness did I notice or share today?",
        "What is one thing I am looking forward to tomorrow?"
    };

    private readonly Random _random = new();
    private readonly List<string> _remainingPrompts = new();

    public string GetRandomPrompt()
    {
        if (_remainingPrompts.Count == 0)
        {
            _remainingPrompts.AddRange(_prompts);
        }

        int index = _random.Next(_remainingPrompts.Count);
        string prompt = _remainingPrompts[index];
        _remainingPrompts.RemoveAt(index);
        return prompt;
    }
}
