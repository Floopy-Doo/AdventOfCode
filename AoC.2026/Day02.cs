using System.Globalization;

namespace AoC._2026;

public class Day02
{
    public static string CalculatePart1(string program)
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
    
        throw new NotImplementedException();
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

    static IEnumerable<char> MapGenerator()
    {
        yield return 'r';
        yield return 'o';
        yield return 'y';
        yield return 'g';
        yield return 'b';
        yield return 'v';
        yield return 'r';
        yield return 'o';
        yield return 'y';
        yield return 'g';
        yield return 'b';
        yield return 'v';
    }
}
