using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day01Facts
{
    [Theory]
    [MemberData(nameof(DataPart01))]
    public void ValidateDay01Part01WithSampleData(string input, string expected)
    {
        string result = Day01.CalculatePart01(input.ReplaceLineEndings(Environment.NewLine));
        
        result.Should().Be(expected);
    }    
    
    [Theory]
    [MemberData(nameof(DataPart02))]
    public void ValidateDay01Part02WithSampleData(string input, string expected)
    {
        string result = Day01.CalculatePart02(input.ReplaceLineEndings(Environment.NewLine));
        
        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay01Part01WithPuzzleInput()
    {
        string result = Day01.CalculatePart01(AocInput.Day01Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("11420235");
    }

    [Fact]
    public void ValidateDay01Part02WithPuzzleInput()
    {
        string result = Day01.CalculatePart02(AocInput.Day01Input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be("54025476");
    }

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76", "186276" }
    };


    public static TheoryData<string, string> DataPart02 => new()
    {
        { "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76", "193050" }
    };
}