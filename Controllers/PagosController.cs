using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/pagos")]
    public class PagosController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public PagosController(
            PitStopDbContext context)
        {
            _context = context;
        }

        // Obtener todos los pagos
        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.Pagos.ToList());
        }

        // Obtener pago por Id
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var pago = _context.Pagos.Find(id);

            if (pago == null)
                return NotFound();

            return Ok(pago);
        }

        // Registrar pago
        [HttpPost]
        public IActionResult Crear(Pago pago)
        {
            var factura =
                _context.Facturas
                .Find(pago.FacturaId);

            if (factura == null)
                return BadRequest(
                    "Factura no encontrada");

            _context.Pagos.Add(pago);

            factura.Estado = "Pagada";

            _context.SaveChanges();

            return Ok(new
            {
                mensaje = "Pago registrado",
                factura
            });
        }

        // Editar pago
        [HttpPut("{id}")]
        public IActionResult Editar(
            int id,
            Pago pago)
        {
            var pagoDb =
                _context.Pagos.Find(id);

            if (pagoDb == null)
                return NotFound();

            pagoDb.Monto =
                pago.Monto;

            pagoDb.Metodo =
                pago.Metodo;

            pagoDb.FechaPago =
                pago.FechaPago;

            _context.SaveChanges();

            return Ok(pagoDb);
        }

        // Eliminar pago
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var pago =
                _context.Pagos.Find(id);

            if (pago == null)
                return NotFound();

            _context.Pagos.Remove(pago);

            _context.SaveChanges();

            return Ok();
        }
    }
}