using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day05Facts
{
    [Theory]
    [MemberData(nameof(DataPart01))]
    public void ValidateDay05Part01WithSampleData(string input, string expected)
    {
        string result = Day05.CalculatePart01(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "[9] [*9] [/2] [1->9] [oct] [bksp]", "4268" },
    };
}
