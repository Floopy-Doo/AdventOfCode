using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day04Facts
{
    [Theory]
    [MemberData(nameof(DataPart01))]
    public void ValidateDay04Part01WithSampleData(string input, string expected)
    {
        string result = Day04.CalculatePart01(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "rgbrgbrgbr", "3" },
        { "?rv", "2" },
        { "o??v???y", "5" },
        { "??bg?v??", "4" },
        { "??b?????", "1" },
        { "???", "1" },
        { "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???", "16" },
    };
}
