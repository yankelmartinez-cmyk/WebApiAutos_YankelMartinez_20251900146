using Microsoft.EntityFrameworkCore;
using WebApiAutos_YankelMartinez_20251900146.Entities;

namespace WebApiAutos_YankelMartinez_20251900146.Infrastructure.Databases
{
    public class AutosDbContext : DbContext
    {
        public AutosDbContext(DbContextOptions options) : base(options)
        {
        }

        // Tablas
        public DbSet<Auto> Autos => Set<Auto>();
        public DbSet<Categoria> Categorias => Set<Categoria>();

        // Mapeos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Auto>(entity =>
            {
                entity.ToTable("Autos");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id").HasColumnType("INT");
                entity.Property(x => x.Nombre).HasColumnName("Nombre").HasColumnType("VARCHAR(250)");
                entity.Property(x => x.Descripcion).HasColumnName("Descripcion").HasColumnType("VARCHAR(500)");
                entity.Property(x => x.CategoriaId).HasColumnName("CategoriaId").HasColumnType("INT");
                entity.Property(x => x.Activo).HasColumnName("Activo").HasColumnType("BIT").HasDefaultValue(true);
            });

            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categorias");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id").HasColumnType("INT");
                entity.Property(x => x.Nombre).HasColumnName("Nombre").HasColumnType("VARCHAR(250)");
                entity.Property(x => x.Activo).HasColumnName("Activo").HasColumnType("BIT").HasDefaultValue(true);
            });
        }
    }
}