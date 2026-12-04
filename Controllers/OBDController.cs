using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/obd")]
    public class OBDController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public OBDController(PitStopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.CodigosOBD.ToList());
        }
    }
}