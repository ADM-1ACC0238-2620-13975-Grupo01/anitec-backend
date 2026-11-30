namespace Anitec.Platform.Iam.Domain.Model.Commands;
/**
 * <summary>
 *     The sign up command
 * </summary>
 * <remarks>
 *     This command object includes the username, password, full name and role to sign up,
 *     plus an optional email
 * </remarks>
 */
public record SignUpCommand(string Username, string Password, string FullName, string Role, string? Email = null);
