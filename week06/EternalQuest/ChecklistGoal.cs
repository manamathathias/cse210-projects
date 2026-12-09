public class ChecklistGoal : Goal
{
    private int _bonus;
    private int _targetCount;
    private int _amountCompleted;

    public ChecklistGoal(string name, string description, int points, int bonus, int targetCount, int amountCompleted = 0)
        : base(name, description, points)
    {
        _bonus = bonus;
        _targetCount = targetCount;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;

        // Award the bonus on the final completion.
        if (IsComplete())
        {
            return Points + _bonus;
        }

        return Points;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string check = IsComplete() ? "[X]" : "[ ]";
        return FormatDetails(check, $" -- Completed {_amountCompleted}/{_targetCount} times");
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{Name}|{Description}|{Points}|{_bonus}|{_targetCount}|{_amountCompleted}";
    }
}