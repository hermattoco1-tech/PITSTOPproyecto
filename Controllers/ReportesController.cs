using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/reportes")]
    public class ReportesController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public ReportesController(
            PitStopDbContext context)
        {
            _context = context;
        }

        [HttpGet("ordenes")]
        public IActionResult Ordenes()
        {
            return Ok(
                _context.OrdenesTrabajo.Count());
        }

        [HttpGet("facturas")]
        public IActionResult Facturas()
        {
            return Ok(
                _context.Facturas.Count());
        }

        [HttpGet("ingresos")]
        public IActionResult Ingresos()
        {
            decimal total =
                _context.Facturas
                .Sum(x => x.Total);

            return Ok(total);
        }
    }
}