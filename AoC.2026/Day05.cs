using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AoC._2026;

public static class Day05
{
    public static string CalculatePart01(string input)
    {
        var allKeys = ParseInput(input);
        var allKeyCommandCombinationsOfMostTree = CreateCommandTreeRec(allKeys, 3, []);

        var result = allKeyCommandCombinationsOfMostTree
            .Select(keys => (keys, ChainKeys(0, keys)))
            .Where(x => x.Item2 > 0)
            .DistinctBy(x => x.Item2)
            .Sum(x => x.Item2);

        return result.ToString(CultureInfo.CurrentCulture);
    }

    public static string CalculatePart02(string input)
    {
        var allKeys = ParseInput(input);

        var set = new HashSet<decimal>(10000);
        var queue = new Queue<(decimal, Key)>(allKeys.Select(x => (0m, x)));
        while (queue.Any())
        {
            var (value, key) = queue.Dequeue();
            var nextValue = ChainKeys(value, [key]);
            
            if (set.Contains(nextValue)) continue;

            set.Add(nextValue);
            foreach (var nextKey in allKeys)
            {
                queue.Enqueue((nextValue, nextKey));
            }
        }

        var result = set.Sum();
        return result.ToString(CultureInfo.CurrentCulture);
    }

    public static IReadOnlyCollection<IReadOnlyCollection<Key>> CreateCommandTreeRec(
        IReadOnlyCollection<Key> availableKeys, 
        int maxDepth,
        Key[] currentCommandChain)
    {
        if (maxDepth == 0) return [currentCommandChain];

        var selectMany = availableKeys
            .SelectMany(key => CreateCommandTreeRec(availableKeys, maxDepth - 1, [..currentCommandChain, key]));
        return selectMany
            .Append(currentCommandChain)
            .ToList();
    }

    public static decimal ChainKeys(decimal initialValue, IReadOnlyCollection<Key> actions)
    {
        return actions.Aggregate(initialValue, (value, key) => ClampToFourDigits(value, Apply(value, key)));

        static decimal Apply(decimal value, Key key) => key switch
        {
            Key.Value x => value * 10 + x.Data,
            Key.Multiply x => value * x.Data,
            Key.Divide x => Convert.ToDecimal((long)(value / x.Data)),
            Key.Replace x => decimal.Parse(value.ToString(CultureInfo.CurrentCulture).Replace(x.Old, x.New)),
            Key.ConvertToOctal => decimal.Parse(Convert.ToString(Convert.ToInt32(value), 8)),
            Key.Backspace => decimal.Parse("0" + value.ToString(CultureInfo.CurrentCulture)[..^1]),
            _ => throw new NotImplementedException()
        };

        static decimal ClampToFourDigits(decimal value, decimal newValue) => 
            newValue > 9999 ? value : newValue;
    }

    public static IReadOnlyCollection<Key> ParseInput(string input)
    {
        IEnumerable<Key> values = Regex.Matches(input, @"\[(\d+)\]")
            .Select(x => new Key.Value(decimal.Parse(x.Groups[1].Value)));
        IEnumerable<Key> multiplies = Regex.Matches(input, @"\[\*(\d+)\]")
            .Select(x => new Key.Multiply(decimal.Parse(x.Groups[1].Value)));
        IEnumerable<Key> divides = Regex.Matches(input, @"\[\/(\d)+\]")
            .Select(x => new Key.Divide(decimal.Parse(x.Groups[1].Value)));
        IEnumerable<Key> replaces = Regex.Matches(input, @"\[(\d+)->(\d+)\]")
            .Select(x => new Key.Replace(x.Groups[1].Value, x.Groups[2].Value));
        IEnumerable<Key> convertToOctals = Regex.Matches(input, @"\[oct\]")
            .Select(x => new Key.ConvertToOctal());
        IEnumerable<Key> backspaces = Regex.Matches(input, @"\[bksp\]")
            .Select(x => new Key.Backspace());

        return values
            .Concat(multiplies)
            .Concat(divides)
            .Concat(replaces)
            .Concat(convertToOctals)
            .Concat(backspaces)
            .ToList();
    }
}

public abstract record Key
{
    public sealed record Value(decimal Data) : Key;

    public sealed record Multiply(decimal Data) : Key;

    public sealed record Divide(decimal Data) : Key;

    public sealed record Replace(string Old, string New) : Key;

    public sealed record ConvertToOctal : Key;

    public sealed record Backspace : Key;
}