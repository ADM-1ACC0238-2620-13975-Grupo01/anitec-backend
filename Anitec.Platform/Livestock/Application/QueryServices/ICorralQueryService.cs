using Anitec.Platform.Livestock.Domain.Model.Entities;
using Anitec.Platform.Livestock.Domain.Model.Queries;

namespace Anitec.Platform.Livestock.Application.QueryServices;

/// <summary>
/// Read-side service for corrals.
/// </summary>
public interface ICorralQueryService
{
    /// <summary>Finds a corral by its id, or null if it does not exist.</summary>
    Task<Corral?> Handle(GetCorralByIdQuery query, CancellationToken cancellationToken);
    /// <summary>Lists every stored corral.</summary>
    Task<IEnumerable<Corral>> Handle(GetAllCorralsQuery query, CancellationToken cancellationToken);
}
