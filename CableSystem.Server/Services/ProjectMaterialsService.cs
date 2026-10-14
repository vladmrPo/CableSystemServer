using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Models;
using Microsoft.EntityFrameworkCore;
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



        public async Task SaveProjectMaterialsBatchAsync(List<ProjectAvailableMaterialDto> dtos)
        {
            if (dtos == null)
                return;

            ProjectMaterial? projectMaterialValue = null;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var dto in dtos)
                {
                    if (dto.IdProjectMaterial > 0)
                    {
                        projectMaterialValue = await _context.ProjectMaterials.FindAsync(dto.IdProjectMaterial);

                        if (projectMaterialValue == null)
                            continue;

                        //!!!!!!!!!!!!!!!projectMaterialValue.Id = dto.IdProjectMaterial;
                        //projectMaterialValue.MaterialRegistryId = dto.IdMaterialsRegistry;
                        projectMaterialValue.Quantity = dto.Quantity;

                    }
                    else
                    {
                        /*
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
                        */
                            continue;

                        //await _context.ProjectMaterials.AddAsync(projectMaterialValue);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }




        public async Task<int> DeleteProjectMaterialAsync(int id)
        {            
            ProjectMaterial? projectMaterialValue = null;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (id > 0)
                {
                    projectMaterialValue = await _context.ProjectMaterials.FindAsync(id);

                    if (projectMaterialValue == null)
                        return 0; 
                    
                    if(projectMaterialValue.CableId!=null)
                    {
                        try
                        {
                            int? cableId = projectMaterialValue.CableId;
                            var cableValue = await _context.CableRoutes
                                .FirstOrDefaultAsync(c => c.Id == cableId);
                            cableValue.IdProjectMaterialCable = null;
                            await _context.SaveChangesAsync();

                        }
                        catch
                        {
                            await transaction.RollbackAsync();
                            return 0;
                        }
                    }

                    if (projectMaterialValue.CableSegmentId!=null)
                    {
                        try
                        {
                            int? CableSegmentId = projectMaterialValue.CableSegmentId;
                            var segmentValue = await _context.CableRouteSegments
                                .FirstOrDefaultAsync(s=>s.Id== CableSegmentId);
                            if (segmentValue.RouteMaterialId != segmentValue.FastenersRouteId)
                            {
                                if (segmentValue.RouteMaterialId == id)
                                    segmentValue.RouteMaterialId = null;
                                if (segmentValue.FastenersRouteId == id)
                                    segmentValue.FastenersRouteId = null;
                            }
                            await _context.SaveChangesAsync();
                        }
                        catch
                        {
                            await transaction.RollbackAsync();
                            return 0;
                        }
                    }


                }
                else
                {
                    return 0;
                }

                _context.ProjectMaterials.Remove(projectMaterialValue);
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
