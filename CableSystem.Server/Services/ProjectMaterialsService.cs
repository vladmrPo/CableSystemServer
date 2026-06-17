using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Models;
//using CableSystem.Server.Services;

namespace CableSystem.Server.Services
{
    public class ProjectMaterialsService : IProjectMaterialsService
    {
        private readonly AppDbContext _context;

        public ProjectMaterialsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveProjectMaterialAsync(ProjectAvailableMaterialDto dto)
        {
            if (dto == null)
                return false;

            ProjectMaterial? projectMaterialValue = null;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (dto.IdProjectMaterial > 0)
                {
                    projectMaterialValue = await _context.ProjectMaterials.FindAsync(dto.IdProjectMaterial);

                    if (projectMaterialValue == null)
                        return false;

                    projectMaterialValue.MaterialRegistryId = dto.IdMaterialsRegistry;
                    projectMaterialValue.Quantity = dto.Quantity;

                }
                else
                {
                    ProjectMaterial newProjectMaterial = new ProjectMaterial();
                    newProjectMaterial.MaterialRegistryId = dto.IdMaterialsRegistry;
                    newProjectMaterial.Quantity = dto.Quantity;

                    if (dto.CableSegmentId > 0)
                        newProjectMaterial.CableSegmentId = dto.CableSegmentId;
                    else if (dto.CableId > 0)
                        newProjectMaterial.CableId = dto.CableId;
                    else if (dto.IdProject > 0)
                        newProjectMaterial.ProjectId = dto.IdProject;
                    else
                        return false;

                    await _context.ProjectMaterials.AddAsync(newProjectMaterial);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();                

                return true;

            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            



        }

    }
}
