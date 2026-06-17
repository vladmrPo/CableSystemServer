using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;

namespace CableSystem.Server.Services
{
    public class ProjectAvailableMaterialsService : IProjectAvailableMaterialsService
    {
        private readonly AppDbContext _context;

        public ProjectAvailableMaterialsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectAvailableMaterialDto>> GetAvailableMaterialsByProjectIdAsync(int projectId)
        {
            return await _context.ProjectAvailableMaterials
                .Where(p => p.IdProject == projectId)
                //.Include(p => p.MaterialRegistry)
                .Select(p => new ProjectAvailableMaterialDto
                {
                    Id = p.Id,
                    IdProject = p.IdProject,
                    IdMaterialsRegistry = p.IdMaterialsRegistry,
                    
                   
                    //NameManufacturer = p.MaterialRegistry != null ? p.MaterialRegistry.Manufacturer : "Неизвестно",
                   ParameterMaterial = "{}",

                    MaterialType = p.MaterialRegistry !=null ? p.MaterialRegistry.MaterialType : "Тип материала не найден",

                    NameMaterial = p.MaterialRegistry.MaterialType == "cable"
                    ? (p.MaterialRegistry != null && p.MaterialRegistry.CableCatalog != null ? p.MaterialRegistry.CableCatalog.NameMaterial : "Название кабеля не найдено")
                    : (p.MaterialRegistry.MaterialType == "conduit"
                    ? (p.MaterialRegistry != null && p.MaterialRegistry.ConduitCatalog != null ? p.MaterialRegistry.ConduitCatalog.NameMaterial : "Название металлорукава не найдено")
                    : "Неизвестный тип материала"),

                    
                    NameManufacturer = p.MaterialRegistry.MaterialType == "cable"
                    ? (p.MaterialRegistry != null && p.MaterialRegistry.CableCatalog != null && p.MaterialRegistry.CableCatalog.Manufacturer != null 
                    ? p.MaterialRegistry.CableCatalog.Manufacturer.NameManufacturer : "Производитель не найден") 
                    : (p.MaterialRegistry.MaterialType == "conduit"
                    ? (p.MaterialRegistry != null && p.MaterialRegistry.ConduitCatalog != null && p.MaterialRegistry.ConduitCatalog.Manufacturer != null
                    ? p.MaterialRegistry.ConduitCatalog.Manufacturer.NameManufacturer : "Производитель не найден")
                    : "Производитель не найден"),
                    

                })
                .ToListAsync();
        }

        public async Task<bool> SaveAvailableMaterialsBatchAsync(List<ProjectAvailableMaterialDto> dtos)
        {
            if (dtos == null || !dtos.Any()) return false;

            int? projectId = dtos.First().IdProject;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Шаг А: Удаляем старые связи проекта
                var oldMaterials = _context.ProjectAvailableMaterials.Where(p => p.IdProject == projectId);
                _context.ProjectAvailableMaterials.RemoveRange(oldMaterials);

                // Шаг Б: Преобразуем DTO в модели
                var newMaterials = dtos.Select(dto => new ProjectAvailableMaterial
                {
                    IdProject = dto.IdProject,
                    IdMaterialsRegistry = dto.IdMaterialsRegistry
                }).ToList();

                await _context.ProjectAvailableMaterials.AddRangeAsync(newMaterials);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw; // Пробрасываем ошибку выше, чтобы ее залогировать или обработать
            }
        }

    }
}
