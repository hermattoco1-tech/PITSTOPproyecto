using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/portal")]
    public class PortalController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public PortalController(
            PitStopDbContext context)
        {
            _context = context;
        }

        [HttpGet("mis-vehiculos")]
        public IActionResult Vehiculos()
        {
            return Ok(
                _context.Vehiculos.ToList());
        }

        [HttpGet("mis-facturas")]
        public IActionResult Facturas()
        {
            return Ok(
                _context.Facturas.ToList());
        }

        [HttpGet("mis-ordenes")]
        public IActionResult Ordenes()
        {
            return Ok(
                _context.OrdenesTrabajo.ToList());
        }
    }
}