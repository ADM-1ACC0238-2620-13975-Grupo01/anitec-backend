using Anitec.Platform.Metrics.Domain.Model.Entities;
using Anitec.Platform.Metrics.Domain.Model.Queries;

namespace Anitec.Platform.Metrics.Application.QueryServices;

/// <summary>
/// Read-side service for the metrics reported by devices.
/// </summary>
public interface IDeviceMetricQueryService
{
    /// <summary>Finds a device metric by its id, or null if it does not exist.</summary>
    Task<DeviceMetric?> Handle(GetDeviceMetricByIdQuery query, CancellationToken cancellationToken);
    /// <summary>Lists every stored device metric.</summary>
    Task<IEnumerable<DeviceMetric>> Handle(GetAllDeviceMetricsQuery query, CancellationToken cancellationToken);
}
