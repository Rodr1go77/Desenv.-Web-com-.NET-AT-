using Microsoft.EntityFrameworkCore;
using EXE12;

namespace EXE12.Data
{
    public class BestTripContext : DbContext
    {
        public BestTripContext(DbContextOptions<BestTripContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; } = null!;
        public DbSet<Reserva> Reservas { get; set; } = null!;
        public DbSet<Destino> Destinos { get; set; } = null!;
    }
}

