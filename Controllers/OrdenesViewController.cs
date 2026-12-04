using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;
using PitStop.API.Services;

namespace PitStop.API.Controllers
{
    public class OrdenesViewController : Controller
    {
        private readonly PitStopDbContext _context;
        private readonly PdfReportService _pdfService;

        public OrdenesViewController(
            PitStopDbContext context,
            PdfReportService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        public IActionResult Index(string buscar = "", string estado = "")
        {
            var ordenes = _context.OrdenesTrabajo.AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
                ordenes = ordenes.Where(o => o.Numero.Contains(buscar) || o.Motivo.Contains(buscar));

            if (!string.IsNullOrEmpty(estado))
                ordenes = ordenes.Where(o => o.Estado == estado);

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            return View(ordenes.OrderByDescending(o => o.FechaCreacion).ToList());
        }

        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(OrdenTrabajo orden)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    orden.Numero = $"OT-{DateTime.Now.Ticks}";
                    orden.FechaCreacion = DateTime.Now;
                    orden.Estado = "Pendiente";
                    _context.OrdenesTrabajo.Add(orden);
                    _context.SaveChanges();
                    TempData["Exito"] = "Orden creada correctamente";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al crear la orden: " + ex.Message;
                }
            }
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(orden);
        }

        public IActionResult Edit(int id)
        {
            var orden = _context.OrdenesTrabajo.Find(id);
            if (orden == null) return NotFound();
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(orden);
        }

        [HttpPost]
        public IActionResult Edit(int id, OrdenTrabajo orden)
        {
            if (id != orden.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.OrdenesTrabajo.Update(orden);
                    _context.SaveChanges();
                    TempData["Exito"] = "Orden actualizada correctamente";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al actualizar: " + ex.Message;
                }
            }
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(orden);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var orden = _context.OrdenesTrabajo.Find(id);
                if (orden == null) return NotFound();
                _context.OrdenesTrabajo.Remove(orden);
                _context.SaveChanges();
                TempData["Exito"] = "Orden eliminada correctamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult DescargarReporte()
        {
            var ordenes = _context.OrdenesTrabajo.ToList();
            var pdfBytes = _pdfService.GenerarReporteOrdenesTrabajo(ordenes);
            return File(pdfBytes, "application/pdf", $"ReporteOrdenes_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}