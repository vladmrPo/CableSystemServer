using CableSystem.Server.Data;
using CableSystem.Server.Models;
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
    }
}
