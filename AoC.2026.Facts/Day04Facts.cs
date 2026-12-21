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

    [Fact]
    public void ValidateDay04Part01WithPuzzleInput()
    {
        string result = Day04.CalculatePart01(AocInput.Day04Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("8221");
    }

    [Theory]
    [MemberData(nameof(DataPart02))]
    public void ValidateDay04Part02WithSampleData(string input, string expected)
    {
        string result = Day04.CalculatePart02(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay04Part02WithPuzzleInput()
    {
        string result = Day04.CalculatePart02(AocInput.Day04Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("1837");
    }

    public static TheoryData<string, string> DataPart02 => new()
    {
        {
            "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r",
            "16"
        },
    };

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
