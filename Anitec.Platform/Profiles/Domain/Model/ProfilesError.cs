namespace Anitec.Platform.Profiles.Domain.Model;

/// <summary>
/// Failure reasons of profile operations. ProfilesActionResultAssembler maps each value to an HTTP status code.
/// </summary>
public enum ProfilesError
{
    /// <summary>No error.</summary>
    None,
    /// <summary>The profile does not exist (404).</summary>
    ProfileNotFound,
    /// <summary>Another profile already uses the email (409).</summary>
    EmailAlreadyRegistered,
    /// <summary>The profile data is not valid (400).</summary>
    InvalidProfileData,
    /// <summary>The operation was cancelled before it finished (409).</summary>
    OperationCancelled,
    /// <summary>The database could not save the change (500).</summary>
    DatabaseError,
    /// <summary>Any other unexpected failure (500).</summary>
    InternalServerError
}
