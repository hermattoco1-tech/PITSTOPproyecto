using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    public class VehiculosViewController : Controller
    {
        private readonly PitStopDbContext _context;

        public VehiculosViewController(
            PitStopDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(
                _context.Vehiculos.ToList());
        }
    }
}