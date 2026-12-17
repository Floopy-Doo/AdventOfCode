using AwesomeAssertions;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace AoC._2026.Facts;

public class Day01Facts
{
    [Theory]
    [MemberData(nameof(Data))]
    public void ValidateDay01WithSampleData(string input, string expected)
    {
        string result = Day01.Calculate(input);
        
        result.Should().Be(expected);
    }

    public static TheoryData<string, string> Data => new TheoryData<string, string>(){
    
        { "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76", "186276"}
    };
}