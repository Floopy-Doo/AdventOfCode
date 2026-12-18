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

        result.Should().Be("TODO");
    }

    public static TheoryData<string, string> DataPart01 => new()
    {
        // one square each
        { "#...#\n.....\n.....\n.....\n#...#", "1" },
        { ".#..#\n.....\n.....\n.#..#\n.....", "1" },
        { ".....\n.....\n.##..\n.##..\n.....", "1" },
        { "#.###\n.##.#\n##.##\n.#.#.\n.##.#", "1" },

        // two squares each
        { "#..#\n.##.\n.##.\n#..#", "2" },
        { "#...#\n.....\n..#.#\n.....\n#.#.#", "2" },
        { "#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", "2" },
        { ".##..\n.##.#\n.....\n#.##.\n..##.", "2" },

        // four small and one large
        { "#.#.#\n.....\n#.#.#\n.....\n#.#.#", "5" },

        // fully filled 5x5
        { "#####\n#####\n#####\n#####\n#####", "30" },
    };
}
