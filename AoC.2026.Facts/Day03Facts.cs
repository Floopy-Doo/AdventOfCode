using System.Numerics;
using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day03Facts
{
    [Theory]
    [MemberData(nameof(DataPart01))]
    public void ValidateDay03Part01WithSampleData(string input, string expected)
    {
        string result = Day03.CalculatePart01(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay03Part01WithPuzzleInput()
    {
        string result = Day03.CalculatePart01(AocInput.Day03Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("371");
    }

    [Fact]
    public void ValidateDay03Part02WithPuzzleInput()
    {
        string result = Day03.CalculatePart02(AocInput.Day03Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("1907");
    }

    [Theory]
    [MemberData(nameof(DataPart02))]
    public void ValidateDay03Part02WithSampleData(string input, string expected)
    {
        string result = Day03.CalculatePart02(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    [Theory]
    [MemberData(nameof(DataParseInput))]
    public void ParseInputMarksEachTreeAsTrue(string input, bool[][] expected)
    {
        bool[][] result = Day03.ParseInput(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }

    [Theory]
    [MemberData(nameof(DataCountPossibleSquares))]
    public void CountPossibleSquaresCountsSquaresWithTopLeftCornerAtPosition(string input, int x, int y, int maxSize, int expected)
    {
        bool[][] grid = Day03.ParseInput(input.ReplaceLineEndings(Environment.NewLine));

        int result = Day03.CountPossibleSquares(x, y, maxSize, grid);

        result.Should().Be(expected);
    }

    [Theory]
    [MemberData(nameof(DataCountPossibleSquaresAllAngles))]
    public void CountPossibleSquaresAllAnglesCountsSquaresWithTopmostCornerAtPosition(string input, int x, int y, int expected)
    {
        var lines = input.Split('\n');
        var width = lines[0].Length;
        var positionsOfTrees = lines
            .SelectMany((line, lineY) => line.Select((value, lineX) => (Value: value, X: lineX, Y: lineY)))
            .Where(tree => tree.Value == '#')
            .ToDictionary(tree => CordToPos(tree.X, tree.Y, width), tree => new Vector2(tree.X, tree.Y));

        int result = Day03.CountPossibleSquaresAllAngles(
            CordToPos(x, y, width), 
            new Day03.TreeField(width, positionsOfTrees));

        result.Should().Be(expected);
        
        static int CordToPos(int x, int y, int width) => y * width + x; 
    }

    public static TheoryData<string, int, int, int> DataCountPossibleSquaresAllAngles => new()
    {
        { "#...#\n.....\n.....\n.....\n#...#", 0, 0, 1 },
        { "#...#\n.....\n.....\n.....\n#...#", 4, 0, 0 },
        { "#...#\n.....\n.....\n.....\n#...#", 0, 4, 0 },
        { "#...#\n.....\n.....\n.....\n#...#", 2, 2, 0 },
        { ".#...\n....#\n.....\n#....\n...#.", 0, 0, 0 },
        { ".#...\n....#\n.....\n#....\n...#.", 1, 0, 1 },
        { ".#...\n....#\n.....\n#....\n...#.", 4, 1, 0 },
        { ".#...\n....#\n.....\n#....\n...#.", 0, 3, 0 },
        { ".#...\n....#\n.....\n#....\n...#.", 3, 4, 0 },
        { "..#..\n.....\n#...#\n.....\n..#..", 2, 0, 1 },
        { "..#..\n.....\n#...#\n.....\n..#..", 0, 2, 0 },
        { "....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 4, 0, 1 },
        { "....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 0, 2, 0 },
        { "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 0, 0, 2 },
        { "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 3, 0, 2 },
        { "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 3, 3, 1 },
        { "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6, 6, 0 },
        { "#####\n#####\n#####\n#####\n#####", 0, 0, 4 },
        { "#####\n#####\n#####\n#####\n#####", 1, 0, 6 },
        { "#####\n#####\n#####\n#####\n#####", 2, 0, 6 },
        { "#####\n#####\n#####\n#####\n#####", 4, 0, 0 },
        { "#.#\n.#.\n#..", 0, 0, 0 },
        
        /*
         * #####
         * #####
         * #####
         * #####
         * #####
         * 
         */
    };

    public static TheoryData<string, bool[][]> DataParseInput => new()
    {
        { "#", [[true]] },
        { ".", [[false]] },
        { "#.\n.#", [[true, false], [false, true]] },
        {
            "#...#\n.....\n..#.#",
            [
                [true, false, false, false, true],
                [false, false, false, false, false],
                [false, false, true, false, true],
            ]
        },
        {
            "##.\n#..\n...\n..#",
            [
                [true, true, false],
                [true, false, false],
                [false, false, false],
                [false, false, true],
            ]
        },
    };

    public static TheoryData<string, int, int, int, int> DataCountPossibleSquares => new()
    {
        { "#...#\n.....\n.....\n.....\n#...#", 0, 0, 5, 1 },
        { "#####\n#####\n#####\n#####\n#####", 0, 0, 5, 4 },
        { "#####\n#####\n#####\n#####\n#####", 2, 2, 3, 2 },
        { "#.#.#\n.....\n#.#.#\n.....\n#.#.#", 0, 0, 5, 2 },
        { "#.#.#\n.....\n#.#.#\n.....\n#.#.#", 2, 2, 3, 1 },
        { "#.\n.#", 0, 0, 2, 0 },
        { ".#\n##", 0, 0, 2, 0 },
        { "#.###\n.##.#\n##.##\n.#.#.\n.##.#", 0, 0, 5, 0 },
        { "#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1, 0, 4, 0 },
    };

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "#...#\n.....\n.....\n.....\n#...#", "1" },
        { ".#..#\n.....\n.....\n.#..#\n.....", "1" },
        { ".....\n.....\n.##..\n.##..\n.....", "1" },
        { "#.###\n.##.#\n##.##\n.#.#.\n.##.#", "1" },
        { "#..#\n.##.\n.##.\n#..#", "2" },
        { "#...#\n.....\n..#.#\n.....\n#.#.#", "2" },
        { "#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", "2" },
        { ".##..\n.##.#\n.....\n#.##.\n..##.", "2" },
        { "#.#.#\n.....\n#.#.#\n.....\n#.#.#", "5" },
        { "#####\n#####\n#####\n#####\n#####", "30" },
    };

    public static TheoryData<string, string> DataPart02 => new()
    {
        { "#...#\n.....\n.....\n.....\n#...#", "1" },
        { ".#...\n....#\n.....\n#....\n...#.", "1" },
        { "..#..\n.....\n#...#\n.....\n..#..", "1" },
        { "....#..\n.......\n#......\n.......\n......#\n.......\n..#....", "1" },
        { "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", "6" },
        { "..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", "6" },
        { "#.###\n.##.#\n##.##\n.#.#.\n.##.#", "5" },
        { "#######\n#######\n#######\n#######\n#######\n#######\n#######", "196" },
    };
}
