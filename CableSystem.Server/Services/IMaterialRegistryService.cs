using CableSystem.Server.DTO;
using CableSystem.Server.Models;

namespace CableSystem.Server.Services
{
    public interface IMaterialRegistryService
    {
        Task<IEnumerable<ProjectAvailableMaterialDto>> GetAllMaterialRegistryAsync();
        Task<int> CreateCableMaterialAsync(CableMaterialDto dto);
        Task<int> CreateConduitMaterialAsync(ConduitMaterialDto dto);
        Task<int> CreateFastenerMaterialAsync(FastenerMaterialDto dto);

    }
}
