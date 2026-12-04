using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/ordenes")]
    public class OrdenesController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public OrdenesController(PitStopDbContext context)
        {
            _context = context;
        }

        // Obtener todas las órdenes
        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.OrdenesTrabajo.ToList());
        }

        // Obtener orden por id
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var orden = _context.OrdenesTrabajo.Find(id);

            if (orden == null)
                return NotFound();

            return Ok(orden);
        }

        // Crear orden
        [HttpPost]
        public IActionResult Crear(OrdenTrabajo orden)
        {
            orden.Estado = "Recibida";
            orden.FechaCreacion = DateTime.Now;

            _context.OrdenesTrabajo.Add(orden);

            _context.SaveChanges();

            return Ok(orden);
        }

        // Editar orden
        [HttpPut("{id}")]
        public IActionResult Editar(
            int id,
            OrdenTrabajo orden)
        {
            var ordenDb =
                _context.OrdenesTrabajo.Find(id);

            if (ordenDb == null)
                return NotFound();

            ordenDb.VehiculoId = orden.VehiculoId;
            ordenDb.ClienteId = orden.ClienteId;
            ordenDb.KmIngreso = orden.KmIngreso;
            ordenDb.Motivo = orden.Motivo;
            ordenDb.Estado = orden.Estado;

            _context.SaveChanges();

            return Ok(ordenDb);
        }

        // Eliminar orden
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var orden =
                _context.OrdenesTrabajo.Find(id);

            if (orden == null)
                return NotFound();

            _context.OrdenesTrabajo.Remove(orden);

            _context.SaveChanges();

            return Ok();
        }

        // Historial de servicios por vehículo
        [HttpGet("historial/{vehiculoId}")]
        public IActionResult Historial(
            int vehiculoId)
        {
            var historial =
                _context.OrdenesTrabajo
                .Where(x => x.VehiculoId == vehiculoId)
                .OrderByDescending(x => x.FechaCreacion)
                .ToList();

            return Ok(historial);
        }
    }
}