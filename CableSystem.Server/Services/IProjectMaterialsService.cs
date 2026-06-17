using CableSystem.Server.DTO;

namespace CableSystem.Server.Services
{
    public interface IProjectMaterialsService
    {
        Task<bool> SaveProjectMaterialAsync(ProjectAvailableMaterialDto dto);
    }
}
