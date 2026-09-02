using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace CableSystem.Server.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly AppDbContext _context;

        public CatalogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CablePropertiesDto>> GetCablePropertiesAsync()
        {
            var CablePropertiesData = await _context.CableProperties
                .AsNoTracking()
                .OrderBy(m => m.PairCount)
                .Select(m => new { m.Id, m.PairCount, m.CoreCount, m.CrossSection })
                .ToListAsync();

            var CablePropertiesDto = CablePropertiesData
                .Select(m => new CablePropertiesDto
                {
                    Id = m.Id,
                    PairCount = m.PairCount,
                    CoreCount = m.CoreCount,
                    CrossSection = m.CrossSection
                })
                .ToList();

            return CablePropertiesDto;

        }

        public async Task<IEnumerable<CableTypeDto>> GetCableTypesAsync()
        {
            var CableTypesData = await _context.CableTypes
            .AsNoTracking()
            .OrderBy(m => m.TypeValue)
            .Select(m => new { m.Id, m.TypeValue })
            .ToListAsync();

            var CableTypeDto = CableTypesData
                .Select(m=>new CableTypeDto
                {
                    Id = m.Id,
                    TypeValue = m.TypeValue
                })
                .ToList();

            return CableTypeDto;
        }

        public async Task<IEnumerable<ConduitTypeDto>> GetConduitTypesAsync()
        {
            var ConduitTypesData = await _context.ConduitTypes
            .AsNoTracking()
            .OrderBy(m => m.TypeValue)
            .Select(m => new { m.Id, m.TypeValue })
            .ToListAsync();

            var ConduitTypeDto = ConduitTypesData
                .Select(m => new ConduitTypeDto
                {
                    Id = m.Id,
                    TypeValue = m.TypeValue
                })
                .ToList();

            return ConduitTypeDto;
        }

        public async Task<IEnumerable<ConduitSizeDto>> GetConduitSizesAsync()
        {
            var ConduitSizesData = await _context.ConduitSizes
            .AsNoTracking()
            .OrderBy(s => s.SizeValue)
            .Select(s => new { s.Id, s.SizeValue })
            .ToListAsync();

            var ConduitSizeDto = ConduitSizesData
                .Select(m => new ConduitSizeDto
                {
                    Id = m.Id,
                    SizeValue = m.SizeValue
                })
                .ToList();

            return ConduitSizeDto;
        }

        public async Task<IEnumerable<ManufacturerDto>> GetManufacturersAsync()
        {
            var ManufacturersData = await _context.Manufacturers
            .AsNoTracking()
            .OrderBy(m => m.NameManufacturer)
            .Select(m => new { m.Id, m.NameManufacturer })
            .ToListAsync();

            var ManufacturerDto = ManufacturersData
                .Select(m => new ManufacturerDto
                {
                    Id = m.Id,
                    NameManufacturer = m.NameManufacturer
                })
                .ToList();

            return ManufacturerDto;
        }

        public async Task<IEnumerable<MaterialTypeDto>> GetMaterialTypeAsync()
        {
            var MaterialTypeData = await _context.MaterialTypes
            .AsNoTracking()
            .OrderBy(m => m.TypeName)
            .Select(m => new { m.Code, m.TypeName})
            .ToListAsync();

            var MaterialTypeDto = MaterialTypeData
                .Select(m => new MaterialTypeDto
                {
                    Code = m.Code,
                    TypeName = m.TypeName
                })
                .ToList();

            return MaterialTypeDto;
        }

        public async Task<IEnumerable<UnitsOfMeasureDto>> GetUnitsAsync()
        {
            var UnitsData = await _context.UnitsOfMeasure
            .AsNoTracking()
            .OrderBy(m => m.Abbreviatation)
            .Select(m => new { m.Id, m.Abbreviatation, m.FullName })
            .ToListAsync();

            var UnitsDto = UnitsData
                .Select(m => new UnitsOfMeasureDto
                {
                    Id = m.Id,
                    Abbreviatation = m.Abbreviatation,
                    FullName = m.FullName
                })
                .ToList();

            return UnitsDto;
        }

        public async Task<int> CreateCablePropertyAsync(CablePropertiesDto dto)
        {
            if (dto == null)
                return 0;

            var existingProperty = await _context.CableProperties
                .FirstOrDefaultAsync(p => p.PairCount == dto.PairCount &&
                                          p.CoreCount == dto.CoreCount &&
                                          p.CrossSection == dto.CrossSection);

            if(existingProperty != null)
                return existingProperty.Id;

            var newProperty = new CableProperties
            {
                PairCount = dto.PairCount,
                CoreCount = dto.CoreCount,
                CrossSection = dto.CrossSection
            };

            _context.CableProperties.Add(newProperty);
            await _context.SaveChangesAsync();

            return newProperty.Id;
        }

        public async Task<int> CreateCableTypeAsync(CableTypeDto dto)
        {
            if (dto == null)
                return 0;

            var existingCableType = await _context.CableTypes
                .FirstOrDefaultAsync(p => p.TypeValue == dto.TypeValue);

            if (existingCableType != null)
                return existingCableType.Id;

            var newCableType = new CableType
            {
                TypeValue = dto.TypeValue                
            };

            _context.CableTypes.Add(newCableType);
            await _context.SaveChangesAsync();

            return newCableType.Id;

        }

        public async Task<int> CreateConduitTypeAsync(ConduitTypeDto dto)
        {
            if (dto == null)
                return 0;

            var existingConduitType = await _context.ConduitTypes
                .FirstOrDefaultAsync(p => p.TypeValue == dto.TypeValue);

            if (existingConduitType != null)
                return existingConduitType.Id;

            var newConduitType = new ConduitType
            {
                TypeValue = dto.TypeValue
            };

            _context.ConduitTypes.Add(newConduitType);
            await _context.SaveChangesAsync();

            return newConduitType.Id;

        }

        public async Task<int> CreateConduitSizeAsync(ConduitSizeDto dto)
        {
            if (dto == null)
                return 0;

            var existingConduitSize = await _context.ConduitSizes
                .FirstOrDefaultAsync(p => p.SizeValue == dto.SizeValue);

            if (existingConduitSize != null)
                return existingConduitSize.Id;

            var newConduitSize = new ConduitSize
            {
                SizeValue = dto.SizeValue
            };

            _context.ConduitSizes.Add(newConduitSize);
            await _context.SaveChangesAsync();

            return newConduitSize.Id;

        }

        public async Task<int> CreateManufacturerAsync(ManufacturerDto dto)
        {
            if (dto == null)
                return 0;

            var existingManufacturer = await _context.Manufacturers
                .FirstOrDefaultAsync(p => p.NameManufacturer == dto.NameManufacturer);

            if (existingManufacturer != null)
                return existingManufacturer.Id;

            var newManufacturer = new Manufacturer
            {
                NameManufacturer = dto.NameManufacturer
            };

            _context.Manufacturers.Add(newManufacturer);
            await _context.SaveChangesAsync();

            return newManufacturer.Id;

        }

       
    }
}
