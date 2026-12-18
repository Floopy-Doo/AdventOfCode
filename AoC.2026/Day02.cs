using System.Globalization;

namespace AoC._2026;

public static class Day02
{
    public static string CalculatePart01(string program)
    {
        return Rec('r', program[0], program[1..]).ToString(CultureInfo.CurrentCulture);

        static decimal Rec(char current, char instruction, string remainingProgram)
        {
            var calcDistance = CalcDistance(current, instruction);
            if (string.IsNullOrEmpty(remainingProgram))
            {
                return calcDistance;
            }

            return calcDistance + Rec(instruction, remainingProgram[0], remainingProgram[1..]);
        }
    }

    public static string CalculatePart02(string program)
    {
        var distanceOrder = new[] { 'r', 'v', 'b', 'g', 'y', 'o' };
        var reorderedProgram = program.OrderBy(x => x switch
        {
            'r' => 1,
            'v' => 2,
            'b' => 3,
            'g' => 4,
            'y' => 5,
            'o' => 6,
            _ => throw new ArgumentOutOfRangeException(nameof(program), program, null),
        })
        .ToArray();
        
        return CalculatePart01(new string(reorderedProgram));
    }

    private static int CalcDistance(char a, char b)
    {
        var distances = new[] { 'r', 'o', 'y', 'g', 'b', 'v' };
        var maxDistance = distances.Length;
        var indexOfA = distances.IndexOf(a);
        var indexOfB = distances.IndexOf(b);

        if (indexOfA > indexOfB) return indexOfB + maxDistance - indexOfA;
        if (indexOfA < indexOfB) return indexOfB - indexOfA;
        return maxDistance;
    }
}
