using Anitec.Platform.Clients.Domain.Model.Entities;
using Anitec.Platform.Clients.Domain.Model.Queries;

namespace Anitec.Platform.Clients.Application.QueryServices;

/// <summary>
/// Read-side service for the links between veterinarians and ranchers.
/// </summary>
public interface IVeterinarianClientQueryService
{
    /// <summary>Lists every rancher link of the veterinarian in the query.</summary>
    Task<IEnumerable<VeterinarianClient>> Handle(GetVeterinarianClientsByVeterinarianIdQuery query, CancellationToken cancellationToken);
    /// <summary>Lists the links addressed to a rancher, only those in <c>query.Status</c> when one is given.</summary>
    Task<IEnumerable<VeterinarianClient>> Handle(GetVeterinarianLinksByRancherIdQuery query, CancellationToken cancellationToken);
}
