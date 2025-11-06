using AutoMapper;
using AutoMapper.QueryableExtensions;
using BibliotecaSERONWeb.Domain.Dtos;
using BibliotecaSERONWeb.Domain.Entities;
using BibliotecaSERONWeb.Domain.Interfaces;
using BibliotecaSERONWeb.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using Microsoft.AspNetCore.Authorization;

namespace BibliotecaSERONWeb.Controllers
{
 [Authorize]
 public class LibrosController : Controller
 {
 private readonly BibliotecaDbContext _context;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public LibrosController(BibliotecaDbContext context, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _context = context;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 // Index: búsqueda por título o autor + paginación
 public async Task<IActionResult> Index(string? search, int page =1, int pageSize =10)
 {
 var query = _context.Libros.Include(l => l.Autor).AsNoTracking();
 if (!string.IsNullOrWhiteSpace(search))
 {
 query = query.Where(l => l.Titulo.Contains(search) || (l.Autor != null && l.Autor.Nombre.Contains(search)));
 }

 var projected = query.ProjectTo<LibroDto>(_mapper.ConfigurationProvider);
 var paged = await projected.ToPagedListAsync(page, pageSize);
 return View(paged);
 }

 // Create GET
 public async Task<IActionResult> Create()
 {
 var autores = await _context.Autores.AsNoTracking().ToListAsync();
 ViewData["Autores"] = new SelectList(autores, "Id", "Nombre");
 return View();
 }

 // Create POST
 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateLibroDto dto)
 {
 if (!ModelState.IsValid)
 {
 var autores = await _context.Autores.AsNoTracking().ToListAsync();
 ViewData["Autores"] = new SelectList(autores, "Id", "Nombre");
 return View(dto);
 }

 var libro = _mapper.Map<Libro>(dto);
 await _unitOfWork.Repository<Libro>().AddAsync(libro);
 await _unitOfWork.CommitAsync();
 return RedirectToAction(nameof(Index));
 }

 // Edit GET
 public async Task<IActionResult> Edit(int id)
 {
 var libro = await _context.Libros.FindAsync(id);
 if (libro is null) return NotFound();
 var dto = _mapper.Map<UpdateLibroDto>(libro);
 var autores = await _context.Autores.AsNoTracking().ToListAsync();
 ViewData["Autores"] = new SelectList(autores, "Id", "Nombre", libro.AutorId);
 return View(dto);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(UpdateLibroDto dto)
 {
 if (!ModelState.IsValid)
 {
 var autores = await _context.Autores.AsNoTracking().ToListAsync();
 ViewData["Autores"] = new SelectList(autores, "Id", "Nombre", dto.AutorId);
 return View(dto);
 }

 var libro = await _unitOfWork.Repository<Libro>().GetByIdAsync(dto.Id);
 if (libro is null) return NotFound();

 _mapper.Map(dto, libro);
 _unitOfWork.Repository<Libro>().Update(libro);
 await _unitOfWork.CommitAsync();
 return RedirectToAction(nameof(Index));
 }

 // Delete GET
 public async Task<IActionResult> Delete(int id)
 {
 var libro = await _context.Libros.Include(l => l.Autor).AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
 if (libro is null) return NotFound();
 return View(libro);
 }

 [HttpPost, ActionName("Delete")]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> DeleteConfirmed(int id)
 {
 var repo = _unitOfWork.Repository<Libro>();
 await repo.RemoveByIdAsync(id);
 await _unitOfWork.CommitAsync();
 return RedirectToAction(nameof(Index));
 }
 }
}
