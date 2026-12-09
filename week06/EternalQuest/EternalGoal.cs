public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return Points;
    }

    // Eternal goals are never complete.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return FormatDetails("[ ]");
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{Name}|{Description}|{Points}";
    }
}