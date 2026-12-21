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

    [Fact]
    public void ValidateDay05Part01WithPuzzleInput()
    {
        string result = Day05.CalculatePart01(AocInput.Day05Input);

        result.Should().Be("18997");
    }

    [Theory]
    [MemberData(nameof(DataPart02))]
    public void ValidateDay05Part02WithSampleData(string input, string expected)
    {
        string result = Day05.CalculatePart02(input.ReplaceLineEndings(Environment.NewLine));

        result.Should().Be(expected);
    }

    [Fact]
    public void ValidateDay05Part02WithPuzzleInput()
    {
        string result = Day05.CalculatePart02(AocInput.Day05Input);

        result.Should().Be("41593922");
    }

    public static TheoryData<string, string> DataPart02 => new()
    {
        { "[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647" },
    };

    [Theory]
    [MemberData(nameof(DataParseInput))]
    public void ParseInputReturnsKeyForEachButton(string input, Key[] expected)
    {
        IReadOnlyCollection<Key> result = Day05.ParseInput(input);

        result.Should().Equal(expected);
    }
    
    [Theory]
    [MemberData(nameof(DataCreateCommandTree))]
    public void CreateCommandTreeWithCombinationOfKeys(IReadOnlyCollection<Key> keys, int depth,  IReadOnlyCollection<IReadOnlyCollection<Key>> expected)
    {
        IReadOnlyCollection<IReadOnlyCollection<Key>> result = Day05.CreateCommandTreeRec(keys, depth, []);

        result
            .Should()
            .BeEquivalentTo(expected , o => o.PreferringRuntimeMemberTypes());
    }

    [Theory]
    [MemberData(nameof(DataChainKeys))]
    public void ChainKeysReturnsDisplayedValueAfterPressingEachKey(decimal initialValue, Key[] keys, decimal expected)
    {
        decimal result = Day05.ChainKeys(initialValue, keys);

        result.Should().Be(expected);
    }

    private static readonly Key Nine = new Key.Value(9);
    private static readonly Key Times9 = new Key.Multiply(9);
    private static readonly Key Half = new Key.Divide(2);
    private static readonly Key OneToNine = new Key.Replace("1", "9");
    private static readonly Key Oct = new Key.ConvertToOctal();
    private static readonly Key Bksp = new Key.Backspace();

    public static TheoryData<string, Key[]> DataParseInput => new()
    {
        { "[9]", [new Key.Value(9)] },
        { "[*9]", [new Key.Multiply(9)] },
        { "[*11]", [new Key.Multiply(11)] },
        { "[/2]", [new Key.Divide(2)] },
        { "[1->11]", [new Key.Replace("1", "11")] },
        { "[oct]", [new Key.ConvertToOctal()] },
        { "[bksp]", [new Key.Backspace()] },
        { "[9] [*9] [/2] [1->9] [oct] [bksp]", [Nine, Times9, Half, OneToNine, Oct, Bksp] },
    };

    public static TheoryData<decimal, Key[], decimal> DataChainKeys => new()
    {
        { 4096, [new Key.Multiply(2)], 8192 },
        { 8192, [new Key.Multiply(2)], 8192 },
        { 4096, [new Key.Multiply(2), new Key.Multiply(2)], 8192 },
        { 0, [], 0 },
        { 26, [], 26 },
        { 0, [new Key.Value(3)], 3 },
        { 0, [new Key.Value(3), new Key.Value(3)], 33 },
        { 0, [new Key.Multiply(11)], 0 },
        { 123, [new Key.Multiply(11)], 1353 },
        { 118, [new Key.Divide(7)], 16 },
        { 118, [new Key.Divide(7), new Key.Divide(7)], 2 },
        { 101, [new Key.Replace("1", "8")], 808 },
        { 0, [new Key.Replace("0", "8")], 8 },
        { 123, [Oct], 173 },
        { 123, [Oct, Oct], 255 },
        { 26, [Bksp], 2 },
        { 26, [Bksp, Bksp], 0 },
        { 26, [Bksp, Bksp, Bksp], 0 },
        { 0, [Nine, Oct, Bksp], 1 },
        { 0, [Nine, Half, Half], 2 },
        { 0, [Nine, Half], 4 },
        { 0, [Nine, Oct, Half], 5 },
        { 0, [Nine, Times9, Bksp], 8 },
        { 0, [Nine], 9 },
        { 0, [Nine, Oct], 11 },
        { 0, [Nine, Oct, Oct], 13 },
        { 0, [Nine, Half, Times9], 36 },
        { 0, [Nine, Times9, Half], 40 },
        { 0, [Nine, Nine, Half], 49 },
        { 0, [Nine, Times9], 81 },
        { 0, [Nine, Times9, OneToNine], 89 },
        { 0, [Nine, Nine], 99 },
        { 0, [Nine, Oct, Nine], 119 },
        { 0, [Nine, Times9, Oct], 121 },
        { 0, [Nine, Nine, Oct], 143 },
        { 0, [Nine, Times9, Times9], 729 },
        { 0, [Nine, Times9, Nine], 819 },
        { 0, [Nine, Nine, Times9], 891 },
        { 0, [Nine, Nine, Nine], 999 },
    };

    public static TheoryData<IReadOnlyCollection<Key>, int, IReadOnlyCollection<IReadOnlyCollection<Key>>>
        DataCreateCommandTree => new()
    {
        { [Nine, Oct], 1, [[Nine], [Oct] ,[]] },
        { [Nine, Oct], 2, [[Nine, Nine], [Nine, Oct], [Oct, Nine], [Oct, Oct], [Nine], [Oct], []] },
        {
            [Nine, Oct], 3,
            [
                [Nine, Nine, Nine], [Nine, Nine, Oct], [Nine, Oct, Nine], [Nine, Oct, Oct], [Oct, Nine, Nine],
                [Oct, Nine, Oct], [Oct, Oct, Nine], [Oct, Oct, Oct], [Nine, Nine], [Nine, Oct], [Oct, Nine], [Oct, Oct],
                [Nine], [Oct], []
            ]
        },
        { [Nine, Oct, Half], 1, [[Nine], [Oct], [Half], []] },
        {
            [Nine, Oct, Half], 2,
            [
                [Nine, Nine], 
                [Nine, Oct], 
                [Nine, Half], 
                [Nine],
                [Oct, Nine], 
                [Oct, Oct], 
                [Oct, Half], 
                [Oct],
                [Half, Nine], 
                [Half, Oct], 
                [Half, Half],
                [Half],
                []
            ]
        }
    };

    public static TheoryData<string, string> DataPart01 => new()
    {
        { "[9] [*9] [/2] [1->9] [oct] [bksp]", "4268" },
    };
}
