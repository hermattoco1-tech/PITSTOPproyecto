using System.ComponentModel.DataAnnotations;

namespace PitStop.API.Models
{
    public class Factura
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de factura es requerido")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una orden de trabajo")]
        public int OrdenTrabajoId { get; set; }

        [Required(ErrorMessage = "El subtotal es requerido")]
        [Range(0.01, 999999999, ErrorMessage = "El subtotal debe ser mayor a 0")]
        public decimal Subtotal { get; set; }

        public decimal IVA { get; set; }

        public decimal Total { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        public string Estado { get; set; }
    }
}