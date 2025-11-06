using System.Diagnostics;
using BibliotecaSERONWeb.Models;
using BibliotecaSERONWeb.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaSERONWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BibliotecaDbContext _context;

        public HomeController(ILogger<HomeController> logger, BibliotecaDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // public catalog: show some books
            var libros = await _context.Libros.Include(l => l.Autor).AsNoTracking().OrderByDescending(l => l.FechaPublicacion).Take(12).ToListAsync();
            return View(libros);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
