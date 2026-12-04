using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/vehiculos")]
    public class VehiculosController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public VehiculosController(PitStopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.Vehiculos.ToList());
        }
    }
}
