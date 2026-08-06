using CableSystem.Server.DTO;

namespace CableSystem.Server.Services
{
    public interface IProjectMaterialsService
    {
        Task<int> SaveProjectMaterialAsync(ProjectAvailableMaterialDto dto);
        Task<int> DeleteProjectMaterialAsync(int id);
    }
}
