using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/alertas")]
    public class AlertasController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public AlertasController(
            PitStopDbContext context)
        {
            _context = context;
        }

        // Obtener todas las alertas
        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(
                _context.AlertasMantenimiento
                .ToList());
        }

        // Obtener alerta por Id
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(
            int id)
        {
            var alerta =
                _context.AlertasMantenimiento
                .Find(id);

            if (alerta == null)
                return NotFound();

            return Ok(alerta);
        }

        // Crear alerta
        [HttpPost]
        public IActionResult Crear(
            AlertaMantenimiento alerta)
        {
            alerta.FechaCalculo =
                DateTime.Now;

            _context.AlertasMantenimiento
                .Add(alerta);

            _context.SaveChanges();

            return Ok(alerta);
        }

        // Editar alerta
        [HttpPut("{id}")]
        public IActionResult Editar(
            int id,
            AlertaMantenimiento alerta)
        {
            var alertaDb =
                _context.AlertasMantenimiento
                .Find(id);

            if (alertaDb == null)
                return NotFound();

            alertaDb.Estado =
                alerta.Estado;

            alertaDb.KmVencimiento =
                alerta.KmVencimiento;

            alertaDb.FechaVencimiento =
                alerta.FechaVencimiento;

            _context.SaveChanges();

            return Ok(alertaDb);
        }

        // Cerrar alerta
        [HttpPut("{id}/cerrar")]
        public IActionResult Cerrar(
            int id)
        {
            var alerta =
                _context.AlertasMantenimiento
                .Find(id);

            if (alerta == null)
                return NotFound();

            alerta.Estado =
                "Cerrada";

            _context.SaveChanges();

            return Ok(alerta);
        }

        // Eliminar alerta
        [HttpDelete("{id}")]
        public IActionResult Eliminar(
            int id)
        {
            var alerta =
                _context.AlertasMantenimiento
                .Find(id);

            if (alerta == null)
                return NotFound();

            _context.AlertasMantenimiento
                .Remove(alerta);

            _context.SaveChanges();

            return Ok();
        }
    }
}