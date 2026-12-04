using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/facturas")]
    public class FacturasController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public FacturasController(
            PitStopDbContext context)
        {
            _context = context;
        }

        // Obtener todas las facturas
        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.Facturas.ToList());
        }

        // Obtener factura por Id
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var factura = _context.Facturas.Find(id);

            if (factura == null)
                return NotFound();

            return Ok(factura);
        }

        // Crear factura
        [HttpPost]
        public IActionResult Crear(Factura factura)
        {
            factura.Numero =
                "PIT-" +
                DateTime.Now.Ticks
                .ToString()
                .Substring(10);

            factura.IVA =
                factura.Subtotal * 0.13m;

            factura.Total =
                factura.Subtotal +
                factura.IVA;

            factura.Estado =
                "Pendiente";

            _context.Facturas.Add(factura);

            _context.SaveChanges();

            return Ok(factura);
        }

        // Editar factura
        [HttpPut("{id}")]
        public IActionResult Editar(
            int id,
            Factura factura)
        {
            var facturaDb =
                _context.Facturas.Find(id);

            if (facturaDb == null)
                return NotFound();

            facturaDb.Subtotal =
                factura.Subtotal;

            facturaDb.IVA =
                factura.Subtotal * 0.13m;

            facturaDb.Total =
                facturaDb.Subtotal +
                facturaDb.IVA;

            facturaDb.Estado =
                factura.Estado;

            _context.SaveChanges();

            return Ok(facturaDb);
        }

        // Eliminar factura
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var factura =
                _context.Facturas.Find(id);

            if (factura == null)
                return NotFound();

            _context.Facturas.Remove(factura);

            _context.SaveChanges();

            return Ok();
        }

        // Marcar como pagada
        [HttpPut("{id}/pagar")]
        public IActionResult Pagar(int id)
        {
            var factura =
                _context.Facturas.Find(id);

            if (factura == null)
                return NotFound();

            factura.Estado = "Pagada";

            _context.SaveChanges();

            return Ok(factura);
        }

        // Anular factura
        [HttpPut("{id}/anular")]
        public IActionResult Anular(int id)
        {
            var factura =
                _context.Facturas.Find(id);

            if (factura == null)
                return NotFound();

            factura.Estado = "Anulada";

            _context.SaveChanges();

            return Ok(factura);
        }
    }
}