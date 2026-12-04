using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;

namespace PitStop.API.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly PitStopDbContext _context;

        public ClientesController(PitStopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Obtener()
        {
            return Ok(_context.Clientes.ToList());
        }

        [HttpPost]
        public IActionResult Crear(Cliente cliente)
        {
            _context.Clientes.Add(cliente);

            _context.SaveChanges();

            return Ok(cliente);
        }
    }
}