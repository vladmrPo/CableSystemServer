using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
            /*
            return await _context.ProjectAvailableMaterials
                .Where(p => p.IdProject == projectId)
                //.Include(p => p.MaterialRegistry)
                .Select(p => new ProjectAvailableMaterialDto
                {
                    Id = p.Id,
                    IdProject = p.IdProject,
                    IdMaterialsRegistry = p.IdMaterialsRegistry,
                                        
                    ParameterMaterial = "{}",

                    MaterialType = p.MaterialRegistry !=null ? p.MaterialRegistry.MaterialType : "Тип материала не найден",

                    NameMaterial = p.MaterialRegistry.MaterialType !=null ?  switch
                    {
                        "cable" => p.MaterialRegistry.CableCatalog.NameMaterial ?? "Название кабеля не найдено",
                        "conduit" => p.MaterialRegistry.ConduitCatalog.NameMaterial ?? "Название металлорукава не найдено",
                        "fastener_kit" or "fastener_single" => p.MaterialRegistry.FastenerCatalog.NameMaterial ?? "Название крепежа не найдено",
                        _ => "Неизвестный тип материала"
                    },


                    
                    NameManufacturer = p.MaterialRegistry.MaterialType == "cable"
                    ? (p.MaterialRegistry != null && p.MaterialRegistry.CableCatalog != null && p.MaterialRegistry.CableCatalog.Manufacturer != null 
                    ? p.MaterialRegistry.CableCatalog.Manufacturer.NameManufacturer : "Производитель не найден") 
                    : (p.MaterialRegistry.MaterialType == "conduit"
                    ? (p.MaterialRegistry != null && p.MaterialRegistry.ConduitCatalog != null && p.MaterialRegistry.ConduitCatalog.Manufacturer != null
                    ? p.MaterialRegistry.ConduitCatalog.Manufacturer.NameManufacturer : "Производитель не найден")
                    : "Производитель не найден"),
                    */

                var rowData = await _context.ProjectAvailableMaterials
                .AsNoTracking()
                .Where(p => p.IdProject == projectId)
                .Select(m => new
                {
                    Id = m.Id,
                    IdProject = m.IdProject,
                    IdMaterialsRegistry = m.IdMaterialsRegistry,
                    ParameterMaterial = "{}",
                    MaterialType = m.MaterialRegistry != null ? m.MaterialRegistry.MaterialType : "Неизвестный тип материала",
                    CableName = m.MaterialRegistry.CableCatalog.NameMaterial,
                    CableManufacturer = m.MaterialRegistry.CableCatalog.Manufacturer,
                    ConduitName = m.MaterialRegistry.ConduitCatalog.NameMaterial,
                    ConduitManufacturer = m.MaterialRegistry.ConduitCatalog.Manufacturer,
                    FastenerName = m.MaterialRegistry.FastenerCatalog.NameMaterial,
                    FastenerManufacturer = m.MaterialRegistry.FastenerCatalog.Manufacturer

                })
                .ToListAsync();

            var availableMaterialsDto = rowData 
            .Select(m => new ProjectAvailableMaterialDto
            {
                Id = m.Id,
                IdProject = m.IdProject,
                IdMaterialsRegistry = m.IdMaterialsRegistry,
                ParameterMaterial = m.ParameterMaterial,
                MaterialType = m.MaterialType,
                NameMaterial = m.MaterialType switch
                {
                    "cable" => m.CableName ?? "Название кабеля не найдено",
                    "conduit" => m.ConduitName ?? "Название металлорукава не найдено",
                    "fastener_kit" or "fastener_single" => m.FastenerName ?? "Название крепежа не найдено",
                    _ => "Неизвестный тип материала"
                },
                NameManufacturer = m.MaterialType switch
                {
                    "cable" => m.CableManufacturer?.NameManufacturer ?? "Название кабеля не найдено",
                    "conduit" => m.ConduitManufacturer?.NameManufacturer ?? "Название металлорукава не найдено",
                    "fastener_kit" or "fastener_single" => m.FastenerManufacturer?.NameManufacturer ?? "Название крепежа не найдено",
                    _ => "Неизвестный производитель"
                }
            })
            .ToList();

            return availableMaterialsDto;
        }
              

        public async Task<(bool IsSuccess, string ErrorMessage)> SaveAvailableMaterialsBatchAsync(List<ProjectAvailableMaterialDto> dtos)
        {
            if (dtos == null || !dtos.Any()) return (false, "Список материалов пуст");

            int? projectId = dtos.First().IdProject;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var oldMaterials = _context.ProjectAvailableMaterials.Where(p => p.IdProject == projectId)
                    .ToList();
                var newMaterials = dtos.Select(dto => new ProjectAvailableMaterial
                {
                    IdProject = dto.IdProject,
                    IdMaterialsRegistry = dto.IdMaterialsRegistry
                });

                var oldRegistryIds = new HashSet<int>(oldMaterials.Select(p => p.IdMaterialsRegistry));
                var newRegistryIds = new HashSet<int>(newMaterials.Select(p => p.IdMaterialsRegistry));

                var newMaterialsAdd = newMaterials
                    .Where(m => !oldRegistryIds.Contains(m.IdMaterialsRegistry))
                    .ToList();

                var oldMaterialsDelet = oldMaterials
                    .Where(m => !newRegistryIds.Contains(m.IdMaterialsRegistry))
                    .ToList();                            

                /*
                var oldMaterials = _context.ProjectAvailableMaterials.Where(p => p.IdProject == projectId)
                    .ToList();

                var newMaterials = dtos.Select(dto => new ProjectAvailableMaterial
                {
                    IdProject = dto.IdProject,
                    IdMaterialsRegistry = dto.IdMaterialsRegistry
                }).ToList();

                var newMaterialsAdd = newMaterials                    
                    .Where(m => !oldMaterials.Any(p => p.IdMaterialsRegistry == m.IdMaterialsRegistry))
                    .ToList();

                var oldMaterialsDelet = oldMaterials
                    .Where(m => !newMaterials.Any(p=>p.IdMaterialsRegistry == m.IdMaterialsRegistry))
                    .ToList();
                */
                _context.ProjectAvailableMaterials.RemoveRange(oldMaterialsDelet);

              

                await _context.ProjectAvailableMaterials.AddRangeAsync(newMaterialsAdd);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, string.Empty);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23503")
            {
                // ИЗМЕНЕНО: Перехватываем ошибку внешнего ключа (23503)
                // Откатываем транзакцию, чтобы база вернулась в исходное состояние
                await transaction.RollbackAsync();

                // Возвращаем понятную ошибку на фронтенд вместо падения сервера
                return (false, "Не удалось сохранить изменения. Некоторые из удаляемых материалов уже используются в кабельном журнале или сегментах проекта. Сначала удалите связи с ними.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw; // Пробрасываем ошибку выше, чтобы ее залогировать или обработать
            }
        }

    }
}
