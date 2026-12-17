using AwesomeAssertions;

namespace AoC._2026.Facts;

public class Day01Facts
{
    [Theory]
    [MemberData(nameof(Data))]
    public void ValidateDay01Part01WithSampleData(string input, string expected)
    {
        string result = Day01.CalculatePart1(input);
        
        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay01Part01WithPuzzleInput()
    {
        string result = Day01.CalculatePart1(AocInput.Day01Input.ReplaceLineEndings("\n"));

        result.Should().Be("11420235");
    }

    public static TheoryData<string, string> Data => new TheoryData<string, string>(){
    
        { "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76", "186276"}
    };
}