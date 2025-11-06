using BibliotecaSERONWeb.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaSERONWeb.Infrastructure.Persistence
{
 public class BibliotecaDbContext : IdentityDbContext
 {
 public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options)
 {
 }

 public DbSet<Autor> Autores { get; set; } = null!;
 public DbSet<Libro> Libros { get; set; } = null!;
 public DbSet<UsuarioBiblioteca> Usuarios { get; set; } = null!;
 public DbSet<Prestamo> Prestamos { get; set; } = null!;
 public DbSet<DetallePrestamo> DetallesPrestamo { get; set; } = null!;

 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
 base.OnModelCreating(modelBuilder);

 modelBuilder.Entity<Autor>(entity =>
 {
 entity.ToTable("Autores");
 entity.HasKey(a => a.Id);
 entity.Property(a => a.Nombre).IsRequired().HasMaxLength(150);
 entity.Property(a => a.Biografia).HasMaxLength(500);
 });

 modelBuilder.Entity<Libro>(entity =>
 {
 entity.ToTable("Libros");
 entity.HasKey(l => l.Id);
 entity.Property(l => l.Titulo).IsRequired().HasMaxLength(250);
 entity.Property(l => l.ISBN).IsRequired().HasMaxLength(150);
 entity.HasIndex(l => l.ISBN).IsUnique();
 entity.Property(l => l.Editorial).HasMaxLength(150);
 entity.Property(l => l.FechaPublicacion).HasColumnType("date");
 entity.Property(l => l.Precio).HasPrecision(18,2);
 entity.Property(l => l.Genero).HasMaxLength(100);
 entity.Property(l => l.IsAvailable).HasDefaultValue(true);

 entity.HasOne(l => l.Autor)
 .WithMany(a => a.Libros)
 .HasForeignKey(l => l.AutorId)
 .OnDelete(DeleteBehavior.Cascade);
 });

 modelBuilder.Entity<UsuarioBiblioteca>(entity =>
 {
 entity.ToTable("Usuarios");
 entity.HasKey(u => u.Id);
 entity.Property(u => u.Nombre).IsRequired().HasMaxLength(150);
 entity.Property(u => u.Email).IsRequired().HasMaxLength(250);
 entity.Property(u => u.Telefono).HasMaxLength(20);
 entity.Property(u => u.FechaRegistro).HasColumnType("datetime2");
 });

 modelBuilder.Entity<Prestamo>(entity =>
 {
 entity.ToTable("Prestamos");
 entity.HasKey(p => p.Id);
 entity.Property(p => p.FechaPrestamo).HasColumnType("datetime2");
 entity.Property(p => p.FechaDevolucionEsperada).HasColumnType("datetime2");
 entity.Property(p => p.FechaDevolucionReal).HasColumnType("datetime2");
 entity.Property(p => p.Multa).HasPrecision(18,2);

 entity.HasOne(p => p.Usuario)
 .WithMany(u => u.Prestamos)
 .HasForeignKey(p => p.UsuarioBibliotecaId)
 .OnDelete(DeleteBehavior.Cascade);
 });

 modelBuilder.Entity<DetallePrestamo>(entity =>
 {
 entity.ToTable("DetallesPrestamo");
 entity.HasKey(d => d.Id);
 entity.Property(d => d.Cantidad).IsRequired();

 entity.HasOne(d => d.Prestamo)
 .WithMany(p => p.Detalles)
 .HasForeignKey(d => d.PrestamoId)
 .OnDelete(DeleteBehavior.Cascade);

 entity.HasOne(d => d.Libro)
 .WithMany()
 .HasForeignKey(d => d.LibroId)
 .OnDelete(DeleteBehavior.Restrict);
 });
 }
 }
}