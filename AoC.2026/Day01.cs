using System.Globalization;

namespace AoC._2026;

public static class Day01
{
    public static string CalculatePart01(string input)
    {
        var values = input.Split(Environment.NewLine);
        var result = values
            .GroupBy(x => x, (x, y) => (C: y.Count(), V: decimal.Parse(x)))
            .OrderByDescending(x => x.C)
            .Take(3)
            .Aggregate(1m, (x, y) => x * y.V);
        return result.ToString(CultureInfo.CurrentCulture);
    }
    
    public static string CalculatePart02(string input)
    {
        var values = input.Split(Environment.NewLine);
        var result = values
            .GroupBy(x => x, (x, y) => (C: y.Count(), V: decimal.Parse(x)))
            .OrderBy(x => x.C)
            .Take(3)
            .Aggregate(1m, (x, y) => x * y.V);
        return result.ToString(CultureInfo.CurrentCulture);
    }
}