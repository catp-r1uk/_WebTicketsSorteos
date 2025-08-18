using Microsoft.EntityFrameworkCore;
using WebTicketsSorteos.Models;

namespace WebTicketsSorteos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>(e =>
            {
                e.ToTable("Tickets");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.FechaCompra).HasColumnName("fecha_compra");
                e.Property(x => x.NumeroTicket).HasColumnName("numero_ticket").HasPrecision(18, 2);
            });
        }
    }
}
