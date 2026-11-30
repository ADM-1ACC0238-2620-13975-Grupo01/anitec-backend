using Anitec.Platform.Devices.Domain.Model.Entities;
using Anitec.Platform.Devices.Domain.Repositories;
using Anitec.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Anitec.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Anitec.Platform.Devices.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// EF Core repository of IoT devices; it only uses the CRUD operations inherited from BaseRepository.
/// </summary>
public class DeviceRepository(AppDbContext context) : BaseRepository<Device>(context), IDeviceRepository
{
}
