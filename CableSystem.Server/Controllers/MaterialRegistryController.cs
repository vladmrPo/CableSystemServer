using Microsoft.AspNetCore.Mvc;
using CableSystem.Server.Models;
using CableSystem.Server.Services;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using CableSystem.Server.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/materialRegistry")]
    public class MaterialRegistryController: ControllerBase
    {
        private readonly IMaterialRegistryService _materialRegistryService;

        public MaterialRegistryController(IMaterialRegistryService materialRegistryService)
        {
            _materialRegistryService = materialRegistryService;
        }

        [HttpGet("material")]
        public async Task<ActionResult<IEnumerable<MaterialRegistry>>> GetMaterialRegistry(string materialType)
        {
            var materials = await _materialRegistryService.GetMaterialRegistryByTypeAsync(materialType);
            return Ok(materials);
        }
    }
}
