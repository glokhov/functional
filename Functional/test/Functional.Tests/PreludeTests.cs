using static Functional.Prelude;

namespace Functional.Tests;

public sealed class PreludeTests
{
    [Fact]
    public void Some_Returns_Some()
    {
        Assert.Equal(new Some<int>(42), Some(42));
    }

    [Fact]
    public void None_Returns_None()
    {
        Assert.Equal(new None(), None());
    }

    [Fact]
    public void Ok_Returns_Ok()
    {
        Assert.Equal(new Ok<int>(42), Ok(42));
    }

    [Fact]
    public void Error_Returns_Error()
    {
        Assert.Equal(new Error<string>("error"), Error("error"));
    }

    [Fact]
    public void Identity_Returns_Input()
    {
        Assert.Equal(42, Identity(42));
        Assert.Equal("text", Identity("text"));
    }

    [Fact]
    public void Choose_With_Identity_Returns_Values_Of_Some()
    {
        List<Option<int>> source = [Some(1), None(), Some(2)];

        var result = source.Choose(Identity);

        Assert.Equal([1, 2], result);
    }

    [Fact]
    public void Choose_Returns_Values_Of_Some()
    {
        List<string> source = ["1", "x", "3"];

        Assert.Equal([1, 3], source.Choose(ParseInt));
    }

    [Fact]
    public void Choose_Returns_Empty_When_All_None()
    {
        List<string> source = ["x", "y"];

        Assert.Empty(source.Choose(ParseInt));
    }

    private static Option<int> ParseInt(string text)
    {
        return int.TryParse(text, out var value) ? Some(value) : None();
    }
}