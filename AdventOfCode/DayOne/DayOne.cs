namespace AdventOfCode.DayOne;

public class DayOne
{
    public static int CalculatePartOne(int startingPoint, string[] input)
    {
        var rotations = input.Select(x => new Rotation
        {
            Direction = x.First(),
            Turns = int.Parse(x[1..])
        }).ToList();

        var current = startingPoint;
        var zeros = 0;

        foreach (var rotation in rotations)
        {
            current = rotation.Direction == 'R'
                ? current + rotation.Turns
                : current - rotation.Turns;

            current = ((current % 100) + 100) % 100;

            if (current == 0)
            {
                zeros++;
            }
        }

        return zeros;
    }

    public static int CalculatePartTwo(int startingPoint, string[] input)
    {
        var rotations = input.Select(x => new Rotation
        {
            Direction = x.First(),
            Turns = int.Parse(x[1..])
        }).ToList();

        var current = startingPoint;
        var zeros = 0;

        foreach (var rotation in rotations)
        {
            if (rotation.Direction == 'R')
            {
                zeros += (current + rotation.Turns) / 100;
                current += rotation.Turns;
            }
            else
            {
                if (rotation.Turns >= current)
                {
                    if (current == 0)
                    {
                        zeros += rotation.Turns / 100;
                    }
                    else
                    {
                        zeros += ((rotation.Turns - current) / 100) + 1;
                    }
                }

                current -= rotation.Turns;
            }

            current = ((current % 100) + 100) % 100;
        }

        return zeros;
    }
}