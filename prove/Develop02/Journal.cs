using System.Text.Json;

class Journal
{
    private readonly List<Entry> _entries = new();

    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    public void Display()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("There are no journal entries yet.\n");
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void Save(string filename)
    {
        string contents = JsonSerializer.Serialize(
            _entries,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filename, contents);
    }

    public void Load(string filename)
    {
        string contents = File.ReadAllText(filename);
        List<Entry> loadedEntries = JsonSerializer.Deserialize<List<Entry>>(contents)
            ?? throw new InvalidDataException("The file does not contain a journal.");

        if (loadedEntries.Any(entry =>
            entry == null
            || string.IsNullOrWhiteSpace(entry.Date)
            || string.IsNullOrWhiteSpace(entry.Prompt)
            || entry.Response == null))
        {
            throw new InvalidDataException("The file contains an invalid journal entry.");
        }

        _entries.Clear();
        _entries.AddRange(loadedEntries);
    }
}
