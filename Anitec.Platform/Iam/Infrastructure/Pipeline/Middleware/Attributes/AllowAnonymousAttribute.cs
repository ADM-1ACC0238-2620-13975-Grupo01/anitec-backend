namespace Anitec.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;

/**
 * This attribute is used to decorate actions that do not require authorization.
 * It can only be applied to methods; RequestAuthorizationMiddleware skips the token check
 * for any action decorated with it.
 */
[AttributeUsage(AttributeTargets.Method)]
public class AllowAnonymousAttribute : Attribute
{
}
