using BibliotecaSERONWeb.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace BibliotecaSERONWeb.Infrastructure.Seeding
{
 public static class DataSeeder
 {
 public static async Task SeedAsync(DbContext context, IServiceProvider services)
 {
 if (context is null) return;

 var db = context;

 // Autores y libros
 if (!await db.Set<Autor>().AnyAsync())
 {
 var autor1 = new Autor { Nombre = "Gabriel García Márquez", Biografia = "Autor colombiano" };
 var autor2 = new Autor { Nombre = "Isabel Allende", Biografia = "Autora chilena" };

 var libro1 = new Libro { Titulo = "Cien años de soledad", ISBN = "111-111", FechaPublicacion = new DateTime(1967,1,1), Autor = autor1, Genero = "Novela", IsAvailable = true };
 var libro2 = new Libro { Titulo = "El amor en los tiempos del cólera", ISBN = "111-112", FechaPublicacion = new DateTime(1985,1,1), Autor = autor1, Genero = "Novela", IsAvailable = true };
 var libro3 = new Libro { Titulo = "La casa de los espíritus", ISBN = "222-111", FechaPublicacion = new DateTime(1982,1,1), Autor = autor2, Genero = "Novela", IsAvailable = true };

 await db.Set<Autor>().AddRangeAsync(autor1, autor2);
 await db.Set<Libro>().AddRangeAsync(libro1, libro2, libro3);
 await db.SaveChangesAsync();
 }

 // Usuarios
 if (!await db.Set<UsuarioBiblioteca>().AnyAsync())
 {
 var u1 = new UsuarioBiblioteca { Nombre = "Juan Perez", Email = "juan.perez@example.com", Telefono = "123456789" };
 var u2 = new UsuarioBiblioteca { Nombre = "Maria Gomez", Email = "maria.gomez@example.com", Telefono = "987654321" };
 await db.Set<UsuarioBiblioteca>().AddRangeAsync(u1, u2);
 await db.SaveChangesAsync();
 }

 // Roles y admin
 var roleManager = services.GetService(typeof(RoleManager<IdentityRole>)) as RoleManager<IdentityRole>;
 var userManager = services.GetService(typeof(UserManager<IdentityUser>)) as UserManager<IdentityUser>;
 if (roleManager != null && userManager != null)
 {
 string[] roles = new[] { "Admin", "User" };
 foreach (var role in roles)
 {
 if (!await roleManager.RoleExistsAsync(role))
 {
 await roleManager.CreateAsync(new IdentityRole(role));
 }
 }

 var adminEmail = "admin@biblioteca.local";
 var admin = await userManager.FindByEmailAsync(adminEmail);
 if (admin == null)
 {
 admin = new IdentityUser { UserName = "admin", Email = adminEmail, EmailConfirmed = true };
 await userManager.CreateAsync(admin, "Admin123!");
 await userManager.AddToRoleAsync(admin, "Admin");
 }
 }
 }
 }
}