using System.Diagnostics.CodeAnalysis;

namespace SharpGuard;

/// <summary>
/// Represents the outcome of an operation that either succeeds with a value or fails with a reason.
/// </summary>
/// <typeparam name="TValue">The type of the success value.</typeparam>
/// <remarks>
/// Use this instead of exceptions for expected failure paths. Exceptions remain appropriate for
/// genuinely exceptional situations; <see cref="Result{TValue}"/> is for business outcomes the
/// caller is expected to handle.
/// </remarks>
public readonly struct Result<TValue> : IResult<TValue>
{
    private readonly TValue? _value;
    private readonly Error? _error;

    private Result(TValue? value, Error? error)
    {
        _value = value;
        _error = error;
        IsSuccess = error is null;
    }

    /// <summary>Creates a successful result carrying <paramref name="value"/>.</summary>
    public static Result<TValue> Success(TValue value) => new(value, null);

    /// <summary>Creates a failed result carrying <paramref name="error"/>.</summary>
    public static Result<TValue> Failure(Error error) => new(default, error);

    /// <summary>Creates a failed result from a validation error code and message.</summary>
    public static Result<TValue> Failure(string code, string message) =>
        Failure(Error.Create(code, message));

    /// <inheritdoc />
    public bool IsSuccess { get; }

    /// <inheritdoc />
    public bool IsFailure => !IsSuccess;

    /// <summary>The success value. Throws when the result represents a failure.</summary>
    /// <exception cref="InvalidOperationException">The result represents a failure.</exception>
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            $"Cannot access the value of a failed result (error: {_error!.Code}).");

    /// <summary>The error. Returns <c>null</c> when the result represents a success.</summary>
    public Error? Error => _error;

    /// <summary>Returns the success value, or the fallback when the result represents a failure.</summary>
    public TValue ValueOr(TValue fallback) => IsSuccess ? _value! : fallback;

    /// <summary>Returns the success value, or the result of <paramref name="fallback"/> on failure.</summary>
    public TValue ValueOr(Func<TValue> fallback) => IsSuccess ? _value! : fallback();

    /// <summary>Attempts to get the success value without throwing.</summary>
    public bool TryGetValue([NotNullWhen(true)] out TValue? value)
    {
        value = _value;
        return IsSuccess;
    }

    /// <summary>Attempts to get the error without throwing.</summary>
    public bool TryGetError([NotNullWhen(true)] out Error? error)
    {
        error = _error;
        return IsFailure;
    }

    /// <summary>Projects the success value, propagating any failure unchanged.</summary>
    public Result<TOut> Map<TOut>(Func<TValue, TOut> map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return IsSuccess ? Result<TOut>.Success(map(_value!)) : Result<TOut>.Failure(_error!);
    }

    /// <summary>Projects the success value, or maps the error into a different failure.</summary>
    public Result<TOut> Map<TOut>(Func<TValue, TOut> map, Func<Error, Error> mapError)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(mapError);
        return IsSuccess ? Result<TOut>.Success(map(_value!)) : Result<TOut>.Failure(mapError(_error!));
    }

    /// <summary>Binds the success value into another result, propagating any failure.</summary>
    public Result<TOut> Bind<TOut>(Func<TValue, Result<TOut>> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);
        return IsSuccess ? bind(_value!) : Result<TOut>.Failure(_error!);
    }

    /// <summary>Invokes the action when the result represents a success.</summary>
    public Result<TValue> Tap(Action<TValue> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (IsSuccess)
        {
            action(_value!);
        }

        return this;
    }

    /// <summary>Implicitly converts a value into a successful result.</summary>
    public static implicit operator Result<TValue>(TValue value) => Success(value);

    /// <summary>Implicitly converts an error into a failed result.</summary>
    public static implicit operator Result<TValue>(Error error) => Failure(error);
}

/// <summary>A result that carries no success value, used for operations that only succeed or fail.</summary>
public readonly struct Result : IResult
{
    private readonly Error? _error;

    private Result(Error? error)
    {
        _error = error;
        IsSuccess = error is null;
    }

    /// <summary>Creates a successful result.</summary>
    public static Result Success() => new(null);

    /// <summary>Creates a failed result carrying <paramref name="error"/>.</summary>
    public static Result Failure(Error error) => new(error);

    /// <summary>Creates a failed result from a validation error code and message.</summary>
    public static Result Failure(string code, string message) =>
        Failure(Error.Create(code, message));

    /// <inheritdoc />
    public bool IsSuccess { get; }

    /// <inheritdoc />
    public bool IsFailure => !IsSuccess;

    /// <summary>The error. Returns <c>null</c> when the result represents a success.</summary>
    public Error? Error => _error;

    /// <summary>Attempts to get the error without throwing.</summary>
    public bool TryGetError([NotNullWhen(true)] out Error? error)
    {
        error = _error;
        return IsFailure;
    }

    /// <summary>Binds this result into another, propagating any failure.</summary>
    public Result<TOut> Bind<TOut>(Func<Result<TOut>> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);
        return IsSuccess ? bind() : Result<TOut>.Failure(_error!);
    }

    /// <summary>Invokes the action when the result represents a success.</summary>
    public Result Tap(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (IsSuccess)
        {
            action();
        }

        return this;
    }

    /// <summary>Converts this result into a result carrying the unit value.</summary>
    public Result<Unit> ToUnit() => IsSuccess ? Result<Unit>.Success(Unit.Value) : Result<Unit>.Failure(_error!);

    /// <summary>Implicitly converts an error into a failed result.</summary>
    public static implicit operator Result(Error error) => Failure(error);
}

/// <summary>A type with a single value, used to express "success without a meaningful value".</summary>
public readonly struct Unit : IEquatable<Unit>
{
    /// <summary>The single <see cref="Unit"/> value.</summary>
    public static readonly Unit Value = default;

    /// <inheritdoc />
    public bool Equals(Unit other) => true;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Unit;

    /// <inheritdoc />
    public override int GetHashCode() => 0;

    /// <inheritdoc />
    public override string ToString() => "()";

    /// <summary>Compares two <see cref="Unit"/> values for equality.</summary>
    public static bool operator ==(Unit left, Unit right) => true;

    /// <summary>Compares two <see cref="Unit"/> values for inequality.</summary>
    public static bool operator !=(Unit left, Unit right) => false;
}
