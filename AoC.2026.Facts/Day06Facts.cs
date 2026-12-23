using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day06Facts
{
    [Theory]
    [MemberData(nameof(DataPart01))]
    public void ValidateDay06Part01WithSampleData(string input, string expected)
    {
        string result = Day06.CalculatePart01(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay06Part01WithPuzzleInput()
    {
        string result = Day06.CalculatePart01(AocInput.Day06Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("1655");
    }

    [Theory]
    [MemberData(nameof(DataGetLinkLookup))]
    public void GetLinkLookupReturnsLinksToAllNeighboursForEachLight(string input, Dictionary<int, int[]> expected)
    {
        Dictionary<int, List<int>> result =
            Day06.GetLinkLookup(input.ReplaceLineEndings(Environment.NewLine));
        result
            .Should()
            .BeEquivalentTo(expected);
    }

    public static TheoryData<string, Dictionary<int, int[]>> DataGetLinkLookup => new()
    {
        {
            "7-8",
            new() { [7] = [8], [8] = [7] }
        },
        {
            "5-7,6,2",
            new() { [5] = [7, 6, 2], [7] = [5], [6] = [5], [2] = [5] }
        },
        {
            "1-2\n2-1",
            new() { [1] = [2], [2] = [1] }
        },
        {
            "1-2\n2-3",
            new() { [1] = [2], [2] = [1, 3], [3] = [2] }
        },
        {
            "12-345,6",
            new() { [12] = [345, 6], [345] = [12], [6] = [12] }
        },
        {
            "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3",
            new()
            {
                [1] = [4, 6, 3],
                [2] = [5, 9],
                [3] = [1, 8],
                [4] = [1, 9],
                [5] = [7, 6, 2],
                [6] = [9, 8, 1, 5],
                [7] = [8, 5],
                [8] = [7, 6, 3],
                [9] = [6, 2, 4],
            }
        },
    };

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3", "6" },
    };
}
