using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    public class ReportesViewController : Controller
    {
        private readonly PitStopDbContext _context;

        public ReportesViewController(
            PitStopDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Clientes =
                _context.Clientes.Count();

            ViewBag.Vehiculos =
                _context.Vehiculos.Count();

            ViewBag.Ordenes =
                _context.OrdenesTrabajo.Count();

            ViewBag.Facturas =
                _context.Facturas.Count();

            ViewBag.TotalFacturado =
                _context.Facturas.Sum(x => x.Total);

            return View();
        }
    }
}