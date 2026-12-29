using SharpGuard;

namespace SharpGuard.Tests;

public class ErrorTests
{
    [Fact]
    public void Create_WithoutMetadata_HasNullMetadata()
    {
        var error = Error.Create("code", "message");

        Assert.Equal("code", error.Code);
        Assert.Equal("message", error.Message);
        Assert.Null(error.Metadata);
    }

    [Fact]
    public void WithMetadata_AddsEntry_AndPreservesOriginal()
    {
        var error = Error.Create("code", "message");

        var updated = error.WithMetadata("field", "email");

        Assert.NotSame(error, updated);
        Assert.Null(error.Metadata);
        Assert.Equal("email", updated.Metadata!["field"]);
    }

    [Fact]
    public void ValidationError_AggregatesErrors()
    {
        var errors = new[]
        {
            Error.Create("field.required", "Field is required."),
            Error.Create("field.invalid", "Field is invalid."),
        };

        var validation = new ValidationError(errors);

        Assert.Equal("validation.failed", validation.Code);
        Assert.Equal(2, validation.Errors.Count);
        Assert.Equal(2, validation.Count);
        Assert.Equal(2, validation.Count());
        Assert.Equal("field.required", validation[0].Code);
    }

    [Fact]
    public void ValidationError_ToError_CarriesIndividualErrors()
    {
        var errors = new[] { Error.Create("field.required", "Field is required.") };

        var error = new ValidationError(errors).ToError();

        Assert.Equal("validation.failed", error.Code);
        Assert.NotNull(error.Metadata);
        Assert.True(error.Metadata!.ContainsKey("errors"));
    }
}
