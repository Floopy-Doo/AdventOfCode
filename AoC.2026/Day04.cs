namespace AoC._2026;

public static class Day04
{
    private const string AllPossibleColors = "roygbv";

    public static string CalculatePart01(string input)
    {
        var result = input.Split(Environment.NewLine)
            .Select(line => PatternSearch(line.ToArray()))
            .Sum();
        
        return result.ToString();
    }

    public static string CalculatePart02(string input)
    {
        var singleBarCode = input.Replace(Environment.NewLine, "");
        var result = PatternSearch(singleBarCode.ToArray());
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

    public static int PatternSearch(char[] input)
    {
        var criticalInput  = input
            .Select((@char, @index) => (Char: @char, Index: @index))
            .Where(x => x.Char != '?')
            .ToList();

        for (int patternLength = 1; patternLength < input.Length; patternLength++)
        {
            var isPattern = IsThereAPatternWithThisSize(patternLength, criticalInput);
            if (isPattern)
            {
                return patternLength;
            }
        }
        
        return input.Length;

        static bool IsThereAPatternWithThisSize(int patternLength, List<(char Char, int Index)> criticalInput)
        {
            var patternComparison = new Dictionary<int, char>();
            foreach (var data in criticalInput)
            {
                var patternIndex = data.Index % patternLength;
                if (patternComparison.TryGetValue(patternIndex, out var patternChar) == false)
                {
                    patternComparison.Add(patternIndex, data.Char);
                    continue;
                }

                if (patternChar == data.Char) continue;
                
                return false;
            }

            return true;
        }
    }
}
