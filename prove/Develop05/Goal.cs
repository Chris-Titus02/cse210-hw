public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Each kind of goal records an event in its own way and returns the points earned.
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // Used when saving the goal to a file.
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string checkbox = "[ ]";
        if (IsComplete())
        {
            checkbox = "[X]";
        }

        return $"{checkbox} {_name} ({_description})";
    }
}
