using CableSystem.Server.Data;
using CableSystem.Server.DTO;
using CableSystem.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/catalog")]
    public class CatalogController: ControllerBase
    {
        private readonly ICatalogService _catalogService;
        public CatalogController(ICatalogService catalogService) => _catalogService = catalogService;

        [HttpGet("cableProperties")]
        public async Task<ActionResult<IEnumerable<CablePropertiesDto>>> GetCablePropertiesAsync()
        {
            var cableProperties = await _catalogService.GetCablePropertiesAsync();
            return Ok(cableProperties);
        }

        [HttpGet("cableTypes")]
        public async Task<ActionResult<IEnumerable<CableTypeDto>>> GetCableTypeAsync()
        {
            var cableTypes = await _catalogService.GetCableTypesAsync();
            return Ok(cableTypes);
        }

        [HttpGet("conduitTypes")]
        public async Task<ActionResult<IEnumerable<ConduitTypeDto>>> GetConduitTypesAsync()
        {
            var conduitTypes = await _catalogService.GetConduitTypesAsync();
            return Ok(conduitTypes);
        }

        [HttpGet("conduitSizes")]
        public async Task<ActionResult<IEnumerable<ConduitSizeDto>>> GetConduitSizesAsync()
        {
            var conduitSizes = await _catalogService.GetConduitSizesAsync();
            return Ok(conduitSizes);
        }

        [HttpGet("manufacturers")]
        public async Task<ActionResult<IEnumerable<ManufacturerDto>>> GetManufacturersAsync()
        {
            var manufacturers = await _catalogService.GetManufacturersAsync();
            return Ok(manufacturers);
        }

        [HttpGet("materialTypes")]
        public async Task<ActionResult<IEnumerable<MaterialTypeDto>>> GetMaterialTypeAsync()
        {
            var materialTypes = await _catalogService.GetMaterialTypeAsync();
            return Ok(materialTypes);
        }

        [HttpGet("units")]
        public async Task<ActionResult<IEnumerable<UnitsOfMeasureDto>>> GetUnitsAsync()
        {
            var unitsOfMeasure = await _catalogService.GetUnitsAsync();
            return Ok(unitsOfMeasure);
        }

        [HttpPost("cableProperties")]
        public async Task<ActionResult<int>> CreateCablePropertyAsync([FromBody] CablePropertiesDto dto)
        {
            var newCablePropertyId = await _catalogService.CreateCablePropertyAsync(dto);
            return Ok(newCablePropertyId);
        }

        [HttpPost("cableTypes")]
        public async Task<ActionResult<int>> CreateCableTypeAsync([FromBody] CableTypeDto dto)
        {
            var newCableTypeId = await _catalogService.CreateCableTypeAsync(dto);
            return Ok(newCableTypeId);
        }

        [HttpPost("conduitTypes")]
        public async Task<ActionResult<int>> CreateConduitTypeAsync([FromBody] ConduitTypeDto dto)
        {
            var newConduitTypeId = await _catalogService.CreateConduitTypeAsync(dto);
            return Ok(newConduitTypeId);
        }

        [HttpPost("conduitSizes")]
        public async Task<ActionResult<int>> CreateConduitSizeAsync([FromBody] ConduitSizeDto dto)
        {
            var newConduitSizeId = await _catalogService.CreateConduitSizeAsync(dto);
            return Ok(newConduitSizeId);
        }

        [HttpPost("manufacturers")]
        public async Task<ActionResult<int>> CreateManufacturerAsync([FromBody] ManufacturerDto dto)
        {
            var newManufacturerId = await _catalogService.CreateManufacturerAsync(dto);
            return Ok(newManufacturerId);
        }
      
    }
}