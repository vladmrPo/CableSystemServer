using CableSystem.Server.DTO;

namespace CableSystem.Server.Services
{
    public interface IProjectMaterialsService
    {
        Task<int> SaveProjectMaterialAsync(ProjectAvailableMaterialDto dto);
        Task SaveProjectMaterialsBatchAsync(List<ProjectAvailableMaterialDto> dtos);
        Task<int> DeleteProjectMaterialAsync(int id);
    }
}
