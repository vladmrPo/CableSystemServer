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
            var rowData = await _context.RegistryMaterials
                .AsNoTracking()
                .Select(m => new
                {
                    Id = 0,
                    IdProject = 0,
                    IdMaterialsRegistry = m.Id,
                    ParameterMaterial = "{}",
                    MaterialType = m.MaterialType,
                    CableName = m.CableCatalog.NameMaterial,
                    CableManufacturer = m.CableCatalog.Manufacturer,
                    ConduitName = m.ConduitCatalog.NameMaterial,
                    ConduitManufacturer = m.ConduitCatalog.Manufacturer,
                    FastenerName = m.FastenerCatalog.NameMaterial,
                    FastenerManufacturer = m.FastenerCatalog.Manufacturer
                })
                .ToListAsync();

            var materialsDto = rowData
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

            return materialsDto;
        }

        public async Task<int> CreateCableMaterialAsync(CableMaterialDto dto)
        {                        
            try
            {
                var newCable = new CableCatalog 
                { 
                    MaterialType = dto.MaterialType,
                    NameMaterial = dto.NameMaterial,
                    ManufacturerId = dto.ManufacturerId,
                    Sku = dto.Sku,
                    UnitId = dto.UnitId,

                    CableTypeId = dto.CableTypeId,
                    CablePropertiesId = dto.CablePropertiesId,
                    OuterDiameterMm = dto.OuterDiameterMm
                };

                _context.CableCatalogs.Add(newCable);
                await _context.SaveChangesAsync();

                return newCable.IdRegistry;

            }
            catch
            {
                throw;
            }
        }

        public async Task<int> CreateConduitMaterialAsync(ConduitMaterialDto dto)
        {
            try
            {
                var newConduit = new ConduitCatalog
                {
                    MaterialType = dto.MaterialType,
                    NameMaterial = dto.NameMaterial,
                    ManufacturerId = dto.ManufacturerId,
                    Sku = dto.Sku,
                    UnitId = dto.UnitId,

                    ConduitTypeId = dto.ConduitTypeId,
                    ConduitSizeId = dto.ConduitSizeId,
                    OuterDiameterMm = dto.OuterDiameterMm,
                    InnerDiameterMm = dto.InnerDiameterMm
                };

                _context.ConduitCatalogs.Add(newConduit);
                await _context.SaveChangesAsync();

                return newConduit.IdRegistry;

            }
            catch
            {
                throw;
            }
        }

        public async Task<int> CreateFastenerMaterialAsync(FastenerMaterialDto dto)
        {
            try
            {
                var newFastener = new FastenerCatalog
                {
                    MaterialType = dto.MaterialType,
                    NameMaterial = dto.NameMaterial,
                    ManufacturerId = dto.ManufacturerId,
                    Sku = dto.Sku,
                    UnitId = dto.UnitId,

                    MinDiameter = dto.MinDiameter,
                    MaxDiameter = dto.MaxDiameter,
                    PackageQuantity = dto.PackageQuantity
                };

                _context.FastenerCatalogs.Add(newFastener);
                await _context.SaveChangesAsync();

                return newFastener.IdRegistry;

            }
            catch
            {
                throw;
            }
        }

        //???
        private async Task<MaterialRegistry> CreateMaterialRegistryAsync(string materialTypeCode, int unit)
        {
            var registryItem = new MaterialRegistry
            {
                MaterialType = materialTypeCode,
                Unit = unit
            };

            _context.RegistryMaterials.Add(registryItem);
            await _context.SaveChangesAsync(); // База генерирует ID, транзакция пока открыта

            return registryItem; // Возвращаем созданный объект с заполненным Id
        }
    }
}
