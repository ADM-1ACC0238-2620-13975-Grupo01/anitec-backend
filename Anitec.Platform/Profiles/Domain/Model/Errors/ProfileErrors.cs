using Anitec.Platform.Shared.Domain.Model;

namespace Anitec.Platform.Profiles.Domain.Model.Errors;

/// <summary>
/// Domain errors of the Profiles context, each with a stable code and a default message.
/// </summary>
public static class ProfileErrors
{
    /// <summary>The profile could not be created.</summary>
    public static readonly Error ProfileCreationFailed =
        new("Profiles.ProfileCreationFailed", "An error occurred while creating the profile.");

    /// <summary>No profile exists with the requested id.</summary>
    public static readonly Error ProfileNotFound =
        new("Profiles.ProfileNotFound", "The specified profile was not found.");
}
