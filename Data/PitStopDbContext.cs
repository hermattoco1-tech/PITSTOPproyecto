using Microsoft.EntityFrameworkCore;
using PitStop.API.Models;

namespace PitStop.API.Data
{
    public class PitStopDbContext : DbContext
    {
        public PitStopDbContext(
            DbContextOptions<PitStopDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Vehiculo> Vehiculos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<OrdenTrabajo> OrdenesTrabajo { get; set; }

        public DbSet<Factura> Facturas { get; set; }

        public DbSet<Pago> Pagos { get; set; }

        public DbSet<CodigoOBD> CodigosOBD { get; set; }

        public DbSet<AlertaMantenimiento>AlertasMantenimiento
        { get; set; }
    }
}