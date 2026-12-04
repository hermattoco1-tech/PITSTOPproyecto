namespace PitStop.API.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        public string Placa { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public int Anio { get; set; }

        public string Color { get; set; }

        public string Combustible { get; set; }

        public int KilometrajeActual { get; set; }

        public int ClienteId { get; set; }
    }
}
