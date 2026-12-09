public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // Recording a bad habit costs points.
    public override int RecordEvent()
    {
        return -Points;
    }

    // Negative goals are never complete.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return FormatDetails("[-]");
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{Name}|{Description}|{Points}";
    }
}