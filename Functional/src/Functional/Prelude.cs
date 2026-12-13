namespace Functional;

/// <summary>
/// Provides a set of functional programming utilities and helpers.
/// </summary>
public static class Prelude
{
    /// <summary>
    /// Creates an <see cref="Option{T}"/> containing the specified value.
    /// </summary>
    public static Some<T> Some<T>(T value) where T : notnull => new(value);

    /// <summary>
    /// Creates an <see cref="Option{T}"/> representing the absence of a value.
    /// </summary>
    public static None None() => new();

    /// <summary>
    /// Creates a <see cref="Result{T, TError}"/> representing a successful result with the specified value.
    /// </summary>
    public static Ok<T> Ok<T>(T value) where T : notnull => new(value);

    /// <summary>
    /// Creates a <see cref="Result{T, TError}"/> representing an error result with the specified error value.
    /// </summary>
    public static Error<T> Error<T>(T value) where T : notnull => new(value);

    /// <summary>
    /// Returns the input value unchanged.
    /// </summary>
    public static T Identity<T>(T value) => value;

    /// <summary>
    /// Applies the given function to each element of the sequence.
    /// Returns a sequence comprised of the results "x" for each element where the function returns <c>Some(x)</c>.
    /// </summary>
    /// <param name="source">The input sequence of type T.</param>
    /// <param name="chooser">A function to transform items of type T into options of type TOutput.</param>
    /// <returns>The result sequence.</returns>
    public static IEnumerable<TOutput> Choose<T, TOutput>(this IEnumerable<T> source, Func<T, Option<TOutput>> chooser)
        where T : notnull where TOutput : notnull
    {
        foreach (var item in source)
        {
            if (chooser(item) is Some<TOutput> some)
            {
                yield return some.Value;
            }
        }
    }
}