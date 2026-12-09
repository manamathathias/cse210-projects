
public class Cycling : Activity
{
    private double _speed;

    public Cycling(DateTime date, int minutes, double speed)
        : base(date, minutes)
    {
        _speed = speed;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetDistance()
    {
        return (GetSpeed() / 60) * LengthMinutes;
    }

    public override double GetPace()
    {
        return LengthMinutes / GetDistance();
    }
}
