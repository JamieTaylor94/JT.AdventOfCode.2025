namespace AdventOfCode;

public class Day01 : BaseDay
{
    private readonly string[] _lines;
    private const int StartingPoint = 50;

    public Day01()
    {
        var input = File.ReadAllText(InputFilePath);
        _lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }

    public override ValueTask<string> Solve_1()
    {
        var result = DayOne.DayOne.CalculatePartOne(StartingPoint, _lines);
        return new ValueTask<string>(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var result = DayOne.DayOne.CalculatePartTwo(StartingPoint, _lines);
        return new ValueTask<string>(result.ToString());
    }
}