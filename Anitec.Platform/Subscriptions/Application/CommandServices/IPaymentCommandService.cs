using Anitec.Platform.Shared.Application.Model;
using Anitec.Platform.Subscriptions.Domain.Model.Commands;
using Anitec.Platform.Subscriptions.Domain.Model.Entities;

namespace Anitec.Platform.Subscriptions.Application.CommandServices;

/// <summary>
/// Application service that records the payments made for a subscription.
/// </summary>
public interface IPaymentCommandService
{
    /// <summary>Saves a payment confirmed by the payment provider and returns it.</summary>
    Task<Result<Payment>> Handle(CreatePaymentCommand command, CancellationToken cancellationToken);
}
