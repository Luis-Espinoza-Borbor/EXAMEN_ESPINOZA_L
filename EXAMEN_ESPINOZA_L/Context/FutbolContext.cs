using Microsoft.EntityFrameworkCore;

public class FutbolContext : DbContext
{
    public DbSet<Futbolista> Futbolistas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=DESKTOP-JJ0AADA\\SQLEXPRESS;Database=Football;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Futbolista>(entity =>
        {
            entity.Property(f => f.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(f => f.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(f => f.Posicion).IsRequired().HasMaxLength(50);
            entity.Property(f => f.EquipoActual).IsRequired().HasMaxLength(100);
            entity.Property(f => f.Nacionalidad).IsRequired().HasMaxLength(50);
        });
    }
}