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

        public async Task<int> SaveProjectMaterialAsync(ProjectAvailableMaterialDto dto)
        {
            if (dto == null)
                return 0;

            ProjectMaterial? projectMaterialValue = null;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (dto.IdProjectMaterial > 0)
                {
                    projectMaterialValue = await _context.ProjectMaterials.FindAsync(dto.IdProjectMaterial);

                    if (projectMaterialValue == null)
                        return 0;

                    //!!!!!!!!!!!!!!!projectMaterialValue.Id = dto.IdProjectMaterial;
                    projectMaterialValue.MaterialRegistryId = dto.IdMaterialsRegistry;
                    projectMaterialValue.Quantity = dto.Quantity;

                }
                else
                {
                    projectMaterialValue = new ProjectMaterial();
                    projectMaterialValue.MaterialRegistryId = dto.IdMaterialsRegistry;
                    projectMaterialValue.Quantity = dto.Quantity;

                    if (dto.CableSegmentId > 0)
                        projectMaterialValue.CableSegmentId = dto.CableSegmentId;
                    else if (dto.CableId > 0)
                        projectMaterialValue.CableId = dto.CableId;
                    else if (dto.IdProject > 0)
                        projectMaterialValue.ProjectId = dto.IdProject;
                    else
                        return 0;

                    await _context.ProjectMaterials.AddAsync(projectMaterialValue);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();                

                return projectMaterialValue.Id;

            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            



        }

    }
}
