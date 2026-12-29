using SharpGuard;

namespace SharpGuard.Tests;

public class ResultTests
{
    [Fact]
    public void Success_IsSuccess_AndCarriesValue()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_IsFailure_AndCarriesError()
    {
        var error = Error.Create("order.not_found", "Order 42 was not found.");
        var result = Result<int>.Failure(error);

        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Value_OnFailedResult_ThrowsWithErrorCode()
    {
        var result = Result<int>.Failure("order.not_found", "Order 42 was not found.");

        var ex = Assert.Throws<InvalidOperationException>(() => result.Value);

        Assert.Contains("order.not_found", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ValueOr_ReturnsFallback_WhenFailed()
    {
        var result = Result<int>.Failure("x", "y");

        Assert.Equal(7, result.ValueOr(7));
    }

    [Fact]
    public void ValueOr_ReturnsValue_WhenSuccessful()
    {
        var result = Result<int>.Success(42);

        Assert.Equal(42, result.ValueOr(7));
    }

    [Fact]
    public void TryGetValue_ReturnsFalse_WhenFailed()
    {
        var result = Result<string>.Failure("x", "y");

        Assert.False(result.TryGetValue(out var value));
        Assert.Null(value);
    }

    [Fact]
    public void Map_ProjectsSuccessValue()
    {
        var result = Result<int>.Success(21);

        var mapped = result.Map(x => x * 2);

        Assert.True(mapped.IsSuccess);
        Assert.Equal(42, mapped.Value);
    }

    [Fact]
    public void Map_PropagatesFailureUnchanged()
    {
        var error = Error.Create("boom", "Something failed.");
        var result = Result<int>.Failure(error);

        var mapped = result.Map(x => x * 2);

        Assert.True(mapped.IsFailure);
        Assert.Same(error, mapped.Error);
    }

    [Fact]
    public void Map_WithErrorMapper_TransformsFailure()
    {
        var result = Result<int>.Failure("inner", "Inner failure.");

        var mapped = result.Map(x => x, _ => Error.Create("outer", "Outer failure."));

        Assert.True(mapped.IsFailure);
        Assert.Equal("outer", mapped.Error!.Code);
    }

    [Fact]
    public void Bind_FlattensNestedResults()
    {
        var result = Result<int>.Success(2);

        var bound = result.Bind(x => Result<string>.Success($"value={x}"));

        Assert.True(bound.IsSuccess);
        Assert.Equal("value=2", bound.Value);
    }

    [Fact]
    public void Bind_PropagatesOuterFailure()
    {
        var result = Result<int>.Failure("outer", "Outer failure.");

        var bound = result.Bind(x => Result<string>.Success("never"));

        Assert.True(bound.IsFailure);
        Assert.Equal("outer", bound.Error!.Code);
    }

    [Fact]
    public void Bind_PropagatesInnerFailure()
    {
        var result = Result<int>.Success(2);

        var bound = result.Bind(_ => Result<string>.Failure("inner", "Inner failure."));

        Assert.True(bound.IsFailure);
        Assert.Equal("inner", bound.Error!.Code);
    }

    [Fact]
    public void Tap_InvokesAction_WhenSuccessful()
    {
        var invoked = false;

        Result<int>.Success(1).Tap(_ => invoked = true);

        Assert.True(invoked);
    }

    [Fact]
    public void Tap_SkipsAction_WhenFailed()
    {
        var invoked = false;

        Result<int>.Failure("x", "y").Tap(_ => invoked = true);

        Assert.False(invoked);
    }

    [Fact]
    public void ImplicitConversion_FromValue_CreatesSuccess()
    {
        Result<int> result = 5;

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
    }

    [Fact]
    public void ImplicitConversion_FromError_CreatesFailure()
    {
        Result<int> result = Error.Create("code", "message");

        Assert.True(result.IsFailure);
        Assert.Equal("code", result.Error!.Code);
    }
}
