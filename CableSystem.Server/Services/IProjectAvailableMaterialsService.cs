using CableSystem.Server.DTO;

namespace CableSystem.Server.Services
{
    public interface IProjectAvailableMaterialsService
    {
        Task<IEnumerable<ProjectAvailableMaterialDto>> GetAvailableMaterialsByProjectIdAsync(int projectId);
        Task<(bool IsSuccess, string ErrorMessage)> SaveAvailableMaterialsBatchAsync(List<ProjectAvailableMaterialDto> dtos);
    }
}
