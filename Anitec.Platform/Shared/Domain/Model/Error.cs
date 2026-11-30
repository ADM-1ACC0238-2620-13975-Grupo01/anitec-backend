namespace Anitec.Platform.Shared.Domain.Model;

/// <summary>
///     Represents a domain error.
/// </summary>
/// <param name="Code">The unique error code.</param>
/// <param name="Message">The error message.</param>
public record Error(string Code, string Message)
{
    // Shared sentinels cover the absence of an error and invalid null success values.
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.");
}
