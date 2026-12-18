namespace AoC._2026;

public static class Day03
{
    public static string CalculatePart01(string input)
    {
        var grid = ParseInput(input);
        int count = 0;

        for (var y = 0; y < grid.Length - 1; y++)
        {
            for (var x = 0; x < grid[y].Length - 1; x++)
            {
                count += CountPossibleSquares(x, y, Math.Min(grid[y].Length - x, grid.Length - y), grid);
            }
        }
        
        return count.ToString();
    }

    public static int CountPossibleSquares(int initialX, int initialY, int maxSize, bool[][] grid)
    {
        if (grid[initialY][initialX] == false) return 0;
        
        int count = 0;
        for (int i = 1; i < maxSize; i++)
        {
            var hasCornerTopLeft = grid[initialY + i][initialX];
            var hasCornerBottomRight = grid[initialY][initialX + i];
            var hasCornerBottomLeft = grid[initialY + i][initialX + i];

            count += hasCornerBottomLeft && hasCornerBottomRight && hasCornerTopLeft ? 1 : 0;
        }

        return count;
    }


    public static bool[][] ParseInput(string input)
    {
        var lines = input.Split(Environment.NewLine);
        return lines.Select(line => line.Select(x => x == '#').ToArray()).ToArray();
    }
}
