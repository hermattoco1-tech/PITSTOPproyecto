using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;

namespace PitStop.API.Controllers
{
    public class ClientesViewController : Controller
    {
        private readonly PitStopDbContext _context;

        public ClientesViewController(PitStopDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Clientes.ToList());
        }
    }
}
