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

        [HttpPost("cable")]
        public async Task<ActionResult<int>> CreateCableMaterialAsync([FromBody] CableMaterialDto dto)
        {
            var newMaterialCable = await _materialRegistryService.CreateCableMaterialAsync(dto);
            return Ok(newMaterialCable);
        }

        [HttpPost("conduit")]
        public async Task<ActionResult<int>> CreateConduitAsync([FromBody] ConduitMaterialDto dto)
        {
            var newMaterialConduit = await _materialRegistryService.CreateConduitMaterialAsync(dto);
            return Ok(newMaterialConduit);
        }

        [HttpPost("fastener")]
        public async Task<ActionResult<int>> CreateFastenerMaterialAsync([FromBody] FastenerMaterialDto dto)
        {
            var newMaterialFastener = await _materialRegistryService.CreateFastenerMaterialAsync(dto);
            return Ok(newMaterialFastener);
        }

    }
}
