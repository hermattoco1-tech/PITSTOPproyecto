namespace PitStop.API.Models
{
    public class AlertaMantenimiento
    {
        public int Id { get; set; }

        public int VehiculoId { get; set; }

        public string Estado { get; set; }

        public int KmVencimiento { get; set; }

        public DateTime FechaVencimiento { get; set; }

        public DateTime FechaCalculo { get; set; }
    }
}