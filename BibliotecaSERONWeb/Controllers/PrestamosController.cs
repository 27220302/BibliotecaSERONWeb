using AutoMapper;
using BibliotecaSERONWeb.Domain.Dtos;
using BibliotecaSERONWeb.Domain.Entities;
using BibliotecaSERONWeb.Domain.Interfaces;
using BibliotecaSERONWeb.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BibliotecaSERONWeb.Controllers
{
 [Authorize]
 public class PrestamosController : Controller
 {
 private readonly BibliotecaDbContext _context;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public PrestamosController(BibliotecaDbContext context, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _context = context;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 // Create GET
 public async Task<IActionResult> Create()
 {
 var usuarios = await _context.Usuarios.AsNoTracking().ToListAsync();
 var libros = await _context.Libros.AsNoTracking().Where(l => l.IsAvailable).Include(l => l.Autor).ToListAsync();
 ViewData["Usuarios"] = new SelectList(usuarios, "Id", "Nombre");
 ViewData["Libros"] = libros;
 return View();
 }

 public class CreatePrestamoRequest
 {
 public int UsuarioId { get; set; }
 public List<int> LibroIds { get; set; } = new();
 }

 // Create POST
 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create([FromBody] CreatePrestamoRequest req)
 {
 if (req == null) return BadRequest("Datos inválidos");
 if (req.UsuarioId <=0) return BadRequest("Usuario inválido");
 if (req.LibroIds == null || req.LibroIds.Count ==0) return BadRequest("No hay libros seleccionados");

 // verificar disponibilidad
 var libros = await _context.Libros.Where(l => req.LibroIds.Contains(l.Id)).ToListAsync();
 if (libros.Count != req.LibroIds.Count) return BadRequest("Alguno de los libros no existe");
 if (libros.Any(l => !l.IsAvailable)) return BadRequest("Alguno de los libros no está disponible");

 // Crear préstamo
 var prestamo = new Prestamo
 {
 UsuarioBibliotecaId = req.UsuarioId,
 FechaPrestamo = DateTime.UtcNow,
 FechaDevolucionEsperada = DateTime.UtcNow.AddDays(14),
 Multa =0m
 };

 await _unitOfWork.Repository<Prestamo>().AddAsync(prestamo);
 await _unitOfWork.CommitAsync();

 // Añadir detalles y marcar libros no disponibles
 foreach(var libro in libros)
 {
 var detalle = new DetallePrestamo { PrestamoId = prestamo.Id, LibroId = libro.Id, Cantidad =1 };
 await _unitOfWork.Repository<DetallePrestamo>().AddAsync(detalle);
 libro.IsAvailable = false;
 _unitOfWork.Repository<Libro>().Update(libro);
 }

 await _unitOfWork.CommitAsync();
 return Ok();
 }
 }
}