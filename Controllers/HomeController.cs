using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    public class HomeController : Controller
    {
        private readonly PitStopDbContext _context;

        public HomeController(PitStopDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Clientes = _context.Clientes.Count();
            ViewBag.Vehiculos = _context.Vehiculos.Count();
            ViewBag.Ordenes = _context.OrdenesTrabajo.Count();
            ViewBag.Facturas = _context.Facturas.Count();

            return View();
        }
    }
}