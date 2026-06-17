using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Models;
using CableSystem.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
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

        [HttpGet("allMaterials")]
        public async Task<ActionResult<IEnumerable<ProjectAvailableMaterialDto>>> GetAllMaterialRegistryAsync()
        {
            var materials = await _materialRegistryService.GetAllMaterialRegistryAsync();
            return Ok(materials);
        }
    }
}
