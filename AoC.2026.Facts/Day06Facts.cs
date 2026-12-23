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

        result.Should().Be("TODO");
    }

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3", "6" },
    };
}
