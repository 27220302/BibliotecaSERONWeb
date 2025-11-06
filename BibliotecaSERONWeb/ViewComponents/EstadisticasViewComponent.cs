using BibliotecaSERONWeb.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaSERONWeb.ViewComponents
{
 public class EstadisticasViewComponent : ViewComponent
 {
 private readonly BibliotecaDbContext _context;

 public EstadisticasViewComponent(BibliotecaDbContext context)
 {
 _context = context;
 }

 public async Task<IViewComponentResult> InvokeAsync()
 {
 var disponibles = await _context.Libros.CountAsync(l => l.IsAvailable);
 var prestamosActivos = await _context.Prestamos.CountAsync(p => p.FechaDevolucionReal == null);
 var usuarios = await _context.Usuarios.CountAsync();

 var model = new { Disponibles = disponibles, PrestamosActivos = prestamosActivos, Usuarios = usuarios };
 return View(model);
 }
 }
}