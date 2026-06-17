using CableSystem.Server.DTO;
using CableSystem.Server.Models;

namespace CableSystem.Server.Services
{
    public interface IMaterialRegistryService
    {
        Task<IEnumerable<ProjectAvailableMaterialDto>> GetAllMaterialRegistryAsync();
    }
}
