using System.Text.RegularExpressions;

namespace AoC._2026;

public static class Day06
{
    public static string CalculatePart01(string input)
    {
        var linkLookups = GetLinkLookup(input);

        var corners = linkLookups.Where(x => x.Value.Count == 2);
        var resultLookup = new Dictionary<int, int>();
        var dfsQueue = new Queue<(int Id, int DistanceToCorner)>(corners.Select(x => (x.Key, 0)));

        while (dfsQueue.Any())
        {
            var (id, distanceToCorner) = dfsQueue.Dequeue();
            if (resultLookup.ContainsKey(id)) continue;

            resultLookup.Add(id, distanceToCorner);
            foreach (var link in linkLookups[id])
            {
                dfsQueue.Enqueue((link, distanceToCorner + 1));
            }
        }

        var centerDistance = resultLookup.Max(x => x.Value);
        var result = resultLookup.Single(x => x.Value == centerDistance);

        return result.Key.ToString();
    }

    public static Dictionary<int, List<int>> GetLinkLookup(string input)
    {
        return input
            .Split(Environment.NewLine)
            .Select(x => Regex.Match(x, @"(?<r>\d+)\-(?:(?<n>\d+)[,]{0,1}){1,}"))
            .Select(x => (Root: int.Parse(x.Groups["r"].Value), Neigebours: x.Groups["n"].Captures.Select(n => int.Parse(n.Value))))
            .SelectMany(x => x.Neigebours.SelectMany(n => new[] { (A: x.Root, B: n), (A: n, B: x.Root) }))
            .Distinct()
            .GroupBy(x => x.A)
            .ToDictionary(x => x.Key, x => x.Select(z => z.B).ToList());
    }
}
