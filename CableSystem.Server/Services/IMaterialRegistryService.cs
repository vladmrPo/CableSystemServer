using CableSystem.Server.Models;

namespace CableSystem.Server.Services
{
    public interface IMaterialRegistryService
    {
        Task<IEnumerable<MaterialRegistry>> GetMaterialRegistryByTypeAsync(string materialType);
    }
}
