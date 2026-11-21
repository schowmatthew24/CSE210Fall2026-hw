using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
public class Goals
{
    private List<BaseGoal> _goalList = new List<BaseGoal>();
    private int _score = 0;
    private int _streak = 0;

    public void AddGoal(BaseGoal goal) => _goalList.Add(goal);

    public void DisplayScoreAndLevel()
    {
        int level = (_score / 1000) + 1;
        string[] ranks = { "Novice Seeker", "Quest Squire", "Habit Knight", "Grand Champion" };
        string rank = level <= 4 ? ranks[level - 1] : $"Level {level} Ninja Unicorn";
        Console.WriteLine($"\nPoints: {_score} | Level {level} ({rank}) | Streak: {_streak}\n");
    }
    public void DisplayGoals(bool details) =>
        _goalList.ForEach(g => Console.WriteLine($"{_goalList.IndexOf(g) + 1}. {(details ? g.GetDetailsString() : g.GetName())}"));

    public void RecordGoalEvent()
    {
        if (_goalList.Count == 0) return;
        DisplayGoals(false);
        Console.Write("Goal # accomplished: ");
        int index = int.Parse(Console.ReadLine()) - 1;
        int earned = (index >= 0 && index < _goalList.Count) ? _goalList[index].RecordEvent() : 0;
        if (earned > 0)
        {
            int bonus = ++_streak >= 3 ? 50 : 0;
            _score += earned + bonus;
            Console.WriteLine($"Earned {earned + bonus} pts! {(bonus > 0 ? "(+50 Streak Bonus)" : "")}");
        }
    }
    public void SaveGoals(string file) =>
        File.WriteAllLines(file, new[] { _score.ToString() }.Concat(_goalList.Select(g => g.GetStringRepresentation())));

    public void LoadGoals(string file)
    {
        if (!File.Exists(file)) return;
        string[] lines = File.ReadAllLines(file);
        _score = int.Parse(lines[0]);
        _goalList = lines.Skip(1).Select<string, BaseGoal>(line =>
        {
            string[] p = line.Split(':'), d = p[1].Split(',');
            return p[0] switch
            {
                "SimpleGoal" => new SimpleGoal(d[0], d[1], int.Parse(d[2]), bool.Parse(d[3])),
                "EternalGoal" => new EternalGoal(d[0], d[1], int.Parse(d[2])),
                _ => new ChecklistGoal(d[0], d[1], int.Parse(d[2]), int.Parse(d[4]), int.Parse(d[3]), int.Parse(d[5]))
            };
        }).ToList();
    }
    internal void DisplayGoalDetails()
    {
        throw new NotImplementedException();
    }
}