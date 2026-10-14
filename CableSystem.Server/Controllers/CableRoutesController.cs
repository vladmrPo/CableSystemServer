using Microsoft.AspNetCore.Mvc;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace CableSystem.Server.Controllers
{
    //проверить скорее всего удалить данный контроллер

    [ApiController]
    [Route("api/cableRoute")]
    public class CableRoutesController : ControllerBase
    {
        [HttpPost]
        public IActionResult RecieveCableRoutes(List<CableRoute> incomingCableRoutes)
        {
            if(incomingCableRoutes==null||incomingCableRoutes.Count==0)
            {
                return BadRequest("Данные не получены");
            }
            Console.WriteLine($"Получено кабелей из Revit: {incomingCableRoutes.Count}");

            return Ok(new { message = "Данные о кабеле успено приняты сервером!" });
        }
    }
}
