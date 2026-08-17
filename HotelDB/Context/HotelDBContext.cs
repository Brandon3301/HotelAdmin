using HotelDB.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelDB.Context
{
    public class HotelDBContext : DbContext
    {
        public HotelDBContext(DbContextOptions<HotelDBContext> options) : base(options){ }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Reservacion> Reservaciones { get; set; }
        public DbSet<Habitaciones> Habitaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapeo explícito a las tablas de la base de datos SQL
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Empleado>().ToTable("Empleados");
            modelBuilder.Entity<Habitaciones>().ToTable("Habitaciones");
            modelBuilder.Entity<Reservacion>().ToTable("Reservaciones");
        }

    }
}
