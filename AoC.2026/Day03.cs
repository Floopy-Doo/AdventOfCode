using System.Numerics;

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

    public static string CalculatePart02(string input)
    {
        var treeField = ParseField(input);

        var count = 0;
        foreach (var tree in treeField.PositionOfTrees)
        {
            count += CountPossibleSquaresAllAngles(tree.Key, treeField);
        }
        return count.ToString();
    }

    public static int CountPossibleSquares(int initialX, int initialY, int maxSize, bool[][] grid)
    {
        if (grid[initialY][initialX] == false) return 0;

        int count = 0;
        for (int i = 1; i < maxSize; i++)
        {
            var hasCornerTopRight = grid[initialY + i][initialX];
            var hasCornerBottomLeft = grid[initialY][initialX + i];
            var hasCornerBottomRight = grid[initialY + i][initialX + i];

            count += hasCornerBottomRight && hasCornerBottomLeft && hasCornerTopRight ? 1 : 0;
        }

        return count;
    }


    public static int CountPossibleSquaresAllAngles(int pos, TreeField treeField)
    {
        if (treeField.PositionOfTrees.ContainsKey(pos) == false) return 0;

        var cornerTopLeftVector = treeField.PositionOfTrees[pos];
        
        var count = 0;
        var allPossibleTopRightCorners = treeField
            .PositionOfTrees
            .Where(x => x.Key > pos && x.Key % treeField.LengthOfField > pos % treeField.LengthOfField);
        foreach (var cornerTopRightData in allPossibleTopRightCorners)
        {
            var edgeVector = cornerTopLeftVector - cornerTopRightData.Value;
            var edgePerpendicularVector = new Vector2(edgeVector.Y, -edgeVector.X);

            var cornerBottomLeftVector = cornerTopLeftVector + edgePerpendicularVector;
            var cornerBottomRightVector = cornerTopRightData.Value + edgePerpendicularVector;
            
            if (cornerBottomLeftVector.X < 0) continue;

            count += IsTree(treeField, cornerBottomLeftVector) && IsTree(treeField, cornerBottomRightVector) ? 1 : 0;
        }
        
        return count;

        static int VectorToPos(Vector2 vector, int lengthOfField) => 
            (int)(vector.Y * lengthOfField + vector.X);

        static bool IsTree(TreeField treeField, Vector2 treeVector) =>
            treeField.PositionOfTrees.ContainsKey(VectorToPos(treeVector, treeField.LengthOfField));
    }


    public static bool[][] ParseInput(string input)
    {
        var lines = input.Split(Environment.NewLine);
        return lines.Select(line => line.Select(x => x == '#').ToArray()).ToArray();
    }

    public static TreeField ParseField(string input)
    {
        var lengthOfField = input.IndexOf(Environment.NewLine, StringComparison.CurrentCulture);
        var positionsOfTrees = input
            .Where(x => Environment.NewLine.Contains(x) == false)
            .Select((x, i) => (Value: x, Pos: i))
            .Where(x => x.Value == '#')
            .ToDictionary(x => x.Pos, x => new Vector2(x.Pos % lengthOfField, x.Pos / lengthOfField));
        
        return new TreeField(lengthOfField, positionsOfTrees);
    }
    
    public sealed record TreeField(int LengthOfField, Dictionary<int, Vector2> PositionOfTrees);
}