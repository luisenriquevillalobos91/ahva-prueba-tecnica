using AhvaPrueba.Models;
using Microsoft.EntityFrameworkCore;

namespace AhvaPrueba.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");

            entity.HasKey(u => u.Id);

            entity.HasIndex(u => new { u.TipoDocumento, u.NumeroDocumento })
                  .IsUnique();

            entity.Property(u => u.TipoDocumento)
                  .HasMaxLength(10)
                  .IsRequired();

            entity.Property(u => u.NumeroDocumento)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(u => u.Password)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(u => u.NombreCompleto)
                  .HasMaxLength(150)
                  .IsRequired();

            entity.Property(u => u.Activo)
                  .HasDefaultValue(true);
        });
    }
}
