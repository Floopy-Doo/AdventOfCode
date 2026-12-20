namespace AoC._2026;

public static class Day04
{
    private const string AllPossibleColors = "roygbv";

    public static string CalculatePart01(string input)
    {
        var result = input.Split(Environment.NewLine)
            .Select(line => DFS(line.ToArray(), []))
            .Sum();
        
        return result.ToString();
    }

    public static string CalculatePart02(string input)
    {
        var singleBarCode = input.Replace(Environment.NewLine, "");
        var result = DFS(singleBarCode.ToArray(), []);
        return result.ToString();
    }
    
    public static int DFS(char[] input, char[] pattern)
    {
        if (input.Length == 0)
        {
            return pattern.Length;
        }

        if (pattern.Length > 0 && CanFinishWithPattern(input, pattern))
        {
            return pattern.Length;
        }

        return AllPossibleColors
            .Where(c => input[0] == c || input[0] == '?')
            .Select(c => DFS(input[1..], [..pattern, c]))
            .Min();
        

        static bool CanFinishWithPattern(char[] input, char[] pattern)
        {
            return input.Select((c, i) => (c, i))
                .Aggregate(true, (b, x) => b && (x.c == '?' || x.c == pattern[x.i % pattern.Length]));
        }
    }
}
