namespace Anitec.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;

/**
 * <summary>
 *     This class is used to store the token settings.
 *     It is used to configure the token settings in the app settings .json file.
 * </summary>
 */
public class TokenSettings
{
    /// <summary>
    ///     Key used to sign and validate the JWT tokens. It is read from the "TokenSettings" section.
    /// </summary>
    public required string Secret { get; set; }
}
