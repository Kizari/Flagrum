namespace Flagrum.Experimental.Lucent;

/// <summary>
/// Generic wrapper class for responses from the Lucent API.
/// </summary>
/// <typeparam name="TValue">The type of the value contained within the response.</typeparam>
internal class ApiResponse<TValue>(TValue value)
{
    public TValue Value { get; } = value;
}