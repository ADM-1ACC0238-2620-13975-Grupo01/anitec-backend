using Anitec.Platform.Shared.Domain.Repositories;
using Anitec.Platform.Subscriptions.Domain.Model.Entities;

namespace Anitec.Platform.Subscriptions.Domain.Repositories;

/// <summary>
/// Repository contract for the payments made for subscriptions.
/// </summary>
public interface IPaymentRepository : IBaseRepository<Payment>
{
    /// <summary>Lists the payments of a user, newest first.</summary>
    Task<IEnumerable<Payment>> FindByUserIdAsync(int userId, CancellationToken cancellationToken);
    /// <summary>Finds the payment with the id assigned by the payment provider, or null if there is none.</summary>
    Task<Payment?> FindByProviderPaymentIdAsync(string providerPaymentId, CancellationToken cancellationToken);
}
