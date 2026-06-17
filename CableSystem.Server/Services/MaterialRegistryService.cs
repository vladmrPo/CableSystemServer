using CableSystem.Server.Data;
using CableSystem.Server.Models;
using CableSystem.Server.DTO;
using Microsoft.EntityFrameworkCore;

namespace CableSystem.Server.Services
{
    public class MaterialRegistryService: IMaterialRegistryService
    {
        private readonly AppDbContext _context;

        public MaterialRegistryService(AppDbContext context)
        {
            _context = context;
        }   
        
        public async Task<IEnumerable<MaterialRegistry>> GetMaterialRegistryByTypeAsync(string materialType)
        {
            var materials = await _context.RegistryMaterials
                .Where(m => m.MaterialType == materialType)
                .AsNoTracking()
                .ToListAsync();
            return materials;
        }

        public async Task<IEnumerable<ProjectAvailableMaterialDto>> GetAllMaterialRegistryAsync()
        {
            var materialsDto = await _context.RegistryMaterials
                .AsNoTracking()
                .Select(m=> new ProjectAvailableMaterialDto
                {
                    Id = 0,
                    IdProject = 0,
                    IdMaterialsRegistry =m.Id,
                    ParameterMaterial = "{}",

                    NameMaterial = m.MaterialType == "cable"
                    ? (m.CableCatalog != null ? m.CableCatalog.NameMaterial : "Название кабеля не найдено")
                    : (m.MaterialType == "conduit"
                    ? (m.ConduitCatalog != null ? m.ConduitCatalog.NameMaterial : "Название металлорукава не найдено")
                    : "Неизвестный тип материала"),

                    NameManufacturer = m.MaterialType == "cable"
                    ? (m.CableCatalog != null && m.CableCatalog.Manufacturer != null ? m.CableCatalog.Manufacturer.NameManufacturer : "Производитель кабеля не найден")
                    : (m.MaterialType == "conduit"
                    ? (m.ConduitCatalog != null && m.ConduitCatalog.Manufacturer != null ? m.ConduitCatalog.Manufacturer.NameManufacturer : "Производитель металлорукава не найден")
                    : "Неизвестный тип материала"),

                    MaterialType = m.MaterialType == "cable"
                    ? (m.CableCatalog != null && m.CableCatalog.NameMaterialType != null ? m.CableCatalog.NameMaterialType.TypeName : "Тип материала не найден")
                    : (m.MaterialType == "conduit"
                    ? (m.ConduitCatalog != null && m.ConduitCatalog.NameMaterialType != null ? m.ConduitCatalog.NameMaterialType.TypeName : "Тип материала не найден")
                    : "Неизвестный тип материала"),

                })
                .ToListAsync();
            //var materialsDto 

            return materialsDto;
        }
    }
}
