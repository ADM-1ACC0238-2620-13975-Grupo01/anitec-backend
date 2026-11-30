using Anitec.Platform.Clients.Domain.Model.Entities;
using Anitec.Platform.Shared.Domain.Repositories;

namespace Anitec.Platform.Clients.Domain.Repositories;

/// <summary>
/// Repository contract for the links between veterinarians and ranchers.
/// </summary>
public interface IVeterinarianClientRepository : IBaseRepository<VeterinarianClient>
{
    /// <summary>Lists every rancher link of a veterinarian.</summary>
    Task<IEnumerable<VeterinarianClient>> FindByVeterinarianIdAsync(int veterinarianId, CancellationToken cancellationToken);
    /// <summary>Lists every veterinarian link addressed to a rancher, newest request first.</summary>
    Task<IEnumerable<VeterinarianClient>> FindByRancherIdAsync(int rancherId, CancellationToken cancellationToken);
    /// <summary>Finds the link between a veterinarian and a rancher, or null if there is none.</summary>
    Task<VeterinarianClient?> FindByVeterinarianIdAndRancherIdAsync(int veterinarianId, int rancherId, CancellationToken cancellationToken);
    /// <summary>Checks whether a veterinarian and a rancher are already linked.</summary>
    Task<bool> ExistsByVeterinarianIdAndRancherIdAsync(int veterinarianId, int rancherId, CancellationToken cancellationToken);
}
