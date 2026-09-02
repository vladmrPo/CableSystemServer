using CableSystem.Server.DTO;

namespace CableSystem.Server.Services
{
    public interface ICatalogService
    {
        Task<IEnumerable<CablePropertiesDto>> GetCablePropertiesAsync();
        Task<IEnumerable<CableTypeDto>> GetCableTypesAsync();
        Task<IEnumerable<ConduitTypeDto>> GetConduitTypesAsync();
        Task<IEnumerable<ConduitSizeDto>> GetConduitSizesAsync();
        Task<IEnumerable<ManufacturerDto>> GetManufacturersAsync();
        Task<IEnumerable<MaterialTypeDto>> GetMaterialTypeAsync();
        Task<IEnumerable<UnitsOfMeasureDto>> GetUnitsAsync();
        Task<int> CreateCablePropertyAsync(CablePropertiesDto dto);
        Task<int> CreateCableTypeAsync(CableTypeDto dto);
        Task<int> CreateConduitTypeAsync(ConduitTypeDto dto);
        Task<int> CreateConduitSizeAsync(ConduitSizeDto dto);
        Task<int> CreateManufacturerAsync(ManufacturerDto dto);
    }
}
