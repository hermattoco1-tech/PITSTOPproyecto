namespace PitStop.API.Models
{
    public class Pago
    {
        public int Id { get; set; }

        public decimal Monto { get; set; }

        public int FacturaId { get; set; }

        public string Metodo { get; set; }

        public DateTime FechaPago { get; set; }
    }
}