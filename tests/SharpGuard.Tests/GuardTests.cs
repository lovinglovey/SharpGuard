using SharpGuard;

namespace SharpGuard.Tests;

public class GuardTests
{
    [Fact]
    public void NotNull_ReturnsValue_WhenNotNull()
    {
        var value = new object();

        Assert.Same(value, Guard.NotNull(value));
    }

    [Fact]
    public void NotNull_Throws_WithCallerParameterName()
    {
        object? value = null;

        var ex = Assert.Throws<ArgumentNullException>(() => Guard.NotNull(value));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void NotNullOrWhiteSpace_ThrowsArgumentException_ForWhitespace()
    {
        var whitespace = "   ";

        var ex = Assert.Throws<ArgumentException>(() => Guard.NotNullOrWhiteSpace(whitespace));

        Assert.Equal("whitespace", ex.ParamName);
    }

    [Fact]
    public void NotNullOrWhiteSpace_ReturnsTrimmedInput()
    {
        var result = Guard.NotNullOrWhiteSpace("hello");

        Assert.Equal("hello", result);
    }

    [Fact]
    public void NotLessThan_AllowsEqualValue()
    {
        Assert.Equal(5, Guard.NotLessThan(5, 5));
    }

    [Fact]
    public void NotLessThan_Throws_WhenBelowMinimum()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.NotLessThan(4, 5));
    }

    [Fact]
    public void GreaterThan_Throws_WhenEqual()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.GreaterThan(5, 5));
    }

    [Fact]
    public void InRange_AllowsBoundaries()
    {
        Assert.Equal(1, Guard.InRange(1, 1, 10));
        Assert.Equal(10, Guard.InRange(10, 1, 10));
    }

    [Fact]
    public void InRange_Throws_WhenOutside()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.InRange(11, 1, 10));
    }

    [Fact]
    public void NotEmpty_Throws_WhenEmptyCollection()
    {
        var empty = Array.Empty<int>();

        var ex = Assert.Throws<ArgumentException>(() => Guard.NotEmpty(empty));

        Assert.Equal("empty", ex.ParamName);
    }

    [Fact]
    public void IsDefined_Throws_WhenEnumValueIsUndefined()
    {
        var undefined = (Severity)99;

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Guard.IsDefined(undefined));

        Assert.Equal("undefined", ex.ParamName);
    }

    [Fact]
    public void IsDefined_ReturnsValue_WhenDefined()
    {
        Assert.Equal(Severity.High, Guard.IsDefined(Severity.High));
    }

    private enum Severity
    {
        Low = 1,
        High = 2,
    }
}
