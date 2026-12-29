using System.Collections;

namespace SharpGuard;

/// <summary>Describes why an operation failed.</summary>
/// <param name="Code">A stable, machine-readable error code such as <c>order.not_found</c>.</param>
/// <param name="Message">A human-readable description of the failure.</param>
/// <param name="Metadata">Optional structured context, for example the field that failed validation.</param>
public sealed record Error(string Code, string Message, IReadOnlyDictionary<string, object?>? Metadata = null)
{
    /// <summary>Creates an error without metadata.</summary>
    public static Error Create(string code, string message) => new(code, message);

    /// <summary>Creates an error with a single metadata entry.</summary>
    public static Error Create(string code, string message, string key, object? value) =>
        new(code, message, new Dictionary<string, object?> { [key] = value });

    /// <summary>Returns a new error with the specified metadata added.</summary>
    public Error WithMetadata(string key, object? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var merged = Metadata is null
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?>(Metadata);
        merged[key] = value;

        return this with { Metadata = merged };
    }
}

/// <summary>Represents a successful operation with no meaningful value.</summary>
public interface IResult
{
    /// <summary>Whether the operation succeeded.</summary>
    bool IsSuccess { get; }

    /// <summary>Whether the operation failed.</summary>
    bool IsFailure { get; }

    /// <summary>The error, or <c>null</c> when the operation succeeded.</summary>
    Error? Error { get; }
}

/// <summary>Represents a successful operation that carries a value.</summary>
/// <typeparam name="TValue">The type of the success value.</typeparam>
public interface IResult<out TValue> : IResult
{
    /// <summary>The success value.</summary>
    TValue Value { get; }
}

/// <summary>Aggregates multiple validation errors into a single failure.</summary>
public sealed class ValidationError : IReadOnlyList<Error>
{
    /// <summary>Creates a validation error from a set of individual errors.</summary>
    public ValidationError(IReadOnlyList<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    /// <summary>The individual validation errors.</summary>
    public IReadOnlyList<Error> Errors { get; }

    /// <summary>The error code shared by all validation failures.</summary>
    public string Code => "validation.failed";

    /// <summary>A human-readable summary of the validation failure.</summary>
    public string Message => "One or more validation errors occurred.";

    /// <summary>The number of individual validation errors.</summary>
    public int Count => Errors.Count;

    /// <summary>Gets the validation error at the specified index.</summary>
    public Error this[int index] => Errors[index];

    /// <summary>Converts this aggregate into a single <see cref="Error"/> carrying all details.</summary>
    public Error ToError() => new(Code, Message, new Dictionary<string, object?>
    {
        ["errors"] = Errors.ToArray(),
    });

    /// <inheritdoc />
    public IEnumerator<Error> GetEnumerator() => Errors.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
