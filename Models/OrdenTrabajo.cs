using System.ComponentModel.DataAnnotations;

namespace PitStop.API.Models
{
    public class OrdenTrabajo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de orden es requerido")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un vehículo")]
        public int VehiculoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        public string Estado { get; set; }

        [Required(ErrorMessage = "El kilometraje es requerido")]
        [Range(0, 999999, ErrorMessage = "El kilometraje debe ser válido")]
        public int KmIngreso { get; set; }

        [Required(ErrorMessage = "El motivo es requerido")]
        [StringLength(500, ErrorMessage = "El motivo no puede exceder 500 caracteres")]
        public string Motivo { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
