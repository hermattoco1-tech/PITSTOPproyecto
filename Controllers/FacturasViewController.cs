using Microsoft.AspNetCore.Mvc;
using PitStop.API.Data;
using PitStop.API.Models;
using PitStop.API.Services;

namespace PitStop.API.Controllers
{
    public class FacturasViewController : Controller
    {
        private readonly PitStopDbContext _context;
        private readonly PdfReportService _pdfService;

        public FacturasViewController(
            PitStopDbContext context,
            PdfReportService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        public IActionResult Index(string buscar = "", string estado = "")
        {
            var facturas = _context.Facturas.AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
                facturas = facturas.Where(f => f.Numero.Contains(buscar));

            if (!string.IsNullOrEmpty(estado))
                facturas = facturas.Where(f => f.Estado == estado);

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            return View(facturas.OrderByDescending(f => f.Id).ToList());
        }

        public IActionResult Create()
        {
            ViewBag.Ordenes = _context.OrdenesTrabajo.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Factura factura)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    factura.Numero = $"FAC-{DateTime.Now.Ticks}";
                    factura.IVA = factura.Subtotal * (decimal)0.13;
                    factura.Total = factura.Subtotal + factura.IVA;
                    factura.Estado = "Pendiente";
                    _context.Facturas.Add(factura);
                    _context.SaveChanges();
                    TempData["Exito"] = "Factura creada correctamente";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al crear la factura: " + ex.Message;
                }
            }
            ViewBag.Ordenes = _context.OrdenesTrabajo.ToList();
            return View(factura);
        }

        public IActionResult Edit(int id)
        {
            var factura = _context.Facturas.Find(id);
            if (factura == null) return NotFound();
            ViewBag.Ordenes = _context.OrdenesTrabajo.ToList();
            return View(factura);
        }

        [HttpPost]
        public IActionResult Edit(int id, Factura factura)
        {
            if (id != factura.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    factura.IVA = factura.Subtotal * (decimal)0.13;
                    factura.Total = factura.Subtotal + factura.IVA;
                    _context.Facturas.Update(factura);
                    _context.SaveChanges();
                    TempData["Exito"] = "Factura actualizada correctamente";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al actualizar: " + ex.Message;
                }
            }
            ViewBag.Ordenes = _context.OrdenesTrabajo.ToList();
            return View(factura);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var factura = _context.Facturas.Find(id);
                if (factura == null) return NotFound();
                _context.Facturas.Remove(factura);
                _context.SaveChanges();
                TempData["Exito"] = "Factura eliminada correctamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult DescargarPDF(int id)
        {
            var factura = _context.Facturas.Find(id);
            if (factura == null) return NotFound();

            var orden = _context.OrdenesTrabajo.Find(factura.OrdenTrabajoId);
            if (orden == null) return NotFound();

            var pdfBytes = _pdfService.GenerarReporteFactura(factura, orden);
            return File(pdfBytes, "application/pdf", $"Factura_{factura.Numero}.pdf");
        }
    }
}