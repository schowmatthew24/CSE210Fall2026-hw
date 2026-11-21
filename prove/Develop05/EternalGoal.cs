using System;
public class EternalGoal : BaseGoal
{
    public EternalGoal(string name, string description, int points) 
        : base(name, description, points)
    {
    }
    public override int RecordEvent()
    {
        return _points;
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetName()},{_description},{_points}";
    }
}