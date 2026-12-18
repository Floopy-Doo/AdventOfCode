using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day02Facts
{
    [Theory]
    [MemberData(nameof(DataPart01))]
    public void ValidateDay02Part01WithSampleData(string input, string expected)
    {
        string result = Day02.CalculatePart1(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay02Part01WithPuzzleInput()
    {
        string result = Day02.CalculatePart1(AocInput.Day02Input);

        result.Should().Be("3505");
    }

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "obbvb", "16" },
        { "roygbv", "11" },
        { "vbgyor", "30" },
        { "vvvvvv", "35" },
    };
}
