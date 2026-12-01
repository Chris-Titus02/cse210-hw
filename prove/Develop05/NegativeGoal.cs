// A bad habit the user is trying to stop. Recording it takes points away.
public class NegativeGoal : Goal
{
    private int _timesRecorded;

    public NegativeGoal(string name, string description, int points) : base(name, description, points)
    {
        _timesRecorded = 0;
    }

    public NegativeGoal(string name, string description, int points, int timesRecorded) : base(name, description, points)
    {
        _timesRecorded = timesRecorded;
    }

    public override int RecordEvent()
    {
        _timesRecorded++;
        return -GetPoints();
    }

    // A bad habit is never "finished", you just keep avoiding it.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- Slipped up {_timesRecorded} times, -{GetPoints()} points each";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_timesRecorded}";
    }
}
