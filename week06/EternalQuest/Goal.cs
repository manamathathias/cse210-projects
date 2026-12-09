public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    protected string Name
    {
        get { return _name; }
    }

    protected string Description
    {
        get { return _description; }
    }

    protected int Points
    {
        get { return _points; }
    }

    // Shared display format for every goal type.
    protected string FormatDetails(string checkMark, string extra = "")
    {
        return $"{checkMark} {Name} ({Description}){extra}";
    }

    // Returns the points earned by this event (negative for bad habits).
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public abstract string GetDetailsString();

    public abstract string GetStringRepresentation();
}