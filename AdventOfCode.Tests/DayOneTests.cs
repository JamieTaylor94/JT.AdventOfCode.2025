using AdventOfCode;
using AdventOfCode.DayOne;

namespace JT.AdventOfCode._2025;

public class DayOneTests
{
    [Fact]
    public void Number_Of_Time_Dial_Points_To_Zero_PartOne()
    {
        var input = new[]
        {
            "L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82",
        };

        var result = DayOne.CalculatePartOne(50, input);

        Assert.Equal(3, result);
    }

    [Fact]
    public void Number_Of_Time_Dial_Points_To_Zero_PartTwo()
    {
        var input = new[]
        {
            "L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82",
        };

        var result = DayOne.CalculatePartTwo(50, input);

        Assert.Equal(6, result);
    }
}