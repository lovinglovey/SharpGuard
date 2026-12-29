using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SharpGuard;

/// <summary>
/// Guard clauses for validating arguments at the boundary of a method.
/// </summary>
/// <remarks>
/// A guard clause fails fast with a precise message naming the offending parameter, which is far
/// easier to diagnose than a <see cref="NullReferenceException"/> surfacing three frames deeper.
/// </remarks>
public static class Guard
{
    /// <summary>Ensures that <paramref name="value"/> is not <c>null</c>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
    public static T NotNull<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : class
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName);
        }

        return value;
    }

    /// <summary>Ensures that a nullable value is not <c>null</c>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
    public static T NotNull<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : struct
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName);
        }

        return value.Value;
    }

    /// <summary>Ensures that a string is neither <c>null</c> nor empty.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or whitespace.</exception>
    public static string NotNullOrWhiteSpace(
        [NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName);
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value must not be empty or whitespace.", parameterName);
        }

        return value;
    }

    /// <summary>Ensures that <paramref name="value"/> is greater than or equal to <paramref name="minimum"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is below the minimum.</exception>
    public static T NotLessThan<T>(T value, T minimum, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(minimum) < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"Value must be greater than or equal to {minimum}.");
        }

        return value;
    }

    /// <summary>Ensures that <paramref name="value"/> is greater than <paramref name="minimum"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not above the minimum.</exception>
    public static T GreaterThan<T>(T value, T minimum, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(minimum) <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"Value must be greater than {minimum}.");
        }

        return value;
    }

    /// <summary>Ensures that <paramref name="value"/> is within the inclusive range.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the range.</exception>
    public static T InRange<T>(T value, T minimum, T maximum, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(minimum) < 0 || value.CompareTo(maximum) > 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"Value must be between {minimum} and {maximum}.");
        }

        return value;
    }

    /// <summary>Ensures that the collection is not <c>null</c> and contains at least one element.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public static IReadOnlyCollection<T> NotEmpty<T>(
        [NotNull] IReadOnlyCollection<T>? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName);
        }

        if (value.Count == 0)
        {
            throw new ArgumentException("Collection must not be empty.", parameterName);
        }

        return value;
    }

    /// <summary>Ensures that the enum value is a defined member of its type.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not defined.</exception>
    public static TEnum IsDefined<TEnum>(TEnum value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"Value is not a defined {typeof(TEnum).Name}.");
        }

        return value;
    }
}
