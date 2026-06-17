using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Data;
using SakilaApp.Models;

namespace SakilaApp.Controllers
{
    [Authorize]
    public class FilmsController : Controller
    {
        private readonly SakilaContext _context;

        public FilmsController(SakilaContext context)
        {
            _context = context;
        }

        // GET: Films
        public async Task<IActionResult> Index(string? buscar, int? duracionMinima, int pagina = 1)
        {
            int tamanioPagina = 10;
            var consulta = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
                consulta = consulta.Where(f => f.Title.Contains(buscar));

            if (duracionMinima.HasValue)
                consulta = consulta.Where(f => f.Length >= duracionMinima.Value);

            int totalRegistros = await consulta.CountAsync();

            var peliculas = await consulta
                .OrderBy(f => f.Title)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.DuracionMinima = duracionMinima;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);

            return View(peliculas);
        }

        // Ejercicio 1 - 10 primeras peliculas ordenadas alfabeticamente
        public async Task<IActionResult> Ejercicio01()
        {
            var peliculas = await _context.Films
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();
            return View("Index", peliculas);
        }

        // GET: Films/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var film = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .FirstOrDefaultAsync(m => m.FilmId == id);

            if (film == null)
                return NotFound();

            return View(film);
        }

        // GET: Films/Create
        [Authorize(Roles = "Administrador,Supervisor")]
        public IActionResult Create()
        {
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId");
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Supervisor")]
        public async Task<IActionResult> Create([Bind("FilmId,Title,Description,ReleaseYear,LanguageId,OriginalLanguageId,RentalDuration,RentalRate,Length,ReplacementCost,LastUpdate,SpecialFeatures,Fulltext")] Film film)
        {
            if (ModelState.IsValid)
            {
                _context.Add(film);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // GET: Films/Edit/5
        [Authorize(Roles = "Administrador,Supervisor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var film = await _context.Films.FindAsync(id);
            if (film == null)
                return NotFound();

            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Supervisor")]
        public async Task<IActionResult> Edit(int id, [Bind("FilmId,Title,Description,ReleaseYear,LanguageId,OriginalLanguageId,RentalDuration,RentalRate,Length,ReplacementCost,LastUpdate,SpecialFeatures,Fulltext")] Film film)
        {
            if (id != film.FilmId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(film);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FilmExists(film.FilmId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // GET: Films/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var film = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .FirstOrDefaultAsync(m => m.FilmId == id);

            if (film == null)
                return NotFound();

            return View(film);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
                _context.Films.Remove(film);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Peliculas por categoria
        public async Task<IActionResult> PeliculasPorCategoria(string? categoria)
        {
            ViewData["Categoria"] = categoria;
            ViewData["Categorias"] = new SelectList(
                await _context.Categories.OrderBy(c => c.Name).ToListAsync(), "Name", "Name", categoria);

            if (string.IsNullOrWhiteSpace(categoria))
                return View(new List<Film>());

            var films = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name.ToLower() == categoria.ToLower()))
                .OrderBy(f => f.Title)
                .ToListAsync();

            return View(films);
        }

        // Peliculas por duracion o anio
        public async Task<IActionResult> PeliculasPorDuracionOAnio(short? duracionMin, short? duracionMax, int? anio)
        {
            ViewData["DuracionMin"] = duracionMin;
            ViewData["DuracionMax"] = duracionMax;
            ViewData["Anio"] = anio;

            var query = _context.Films.AsQueryable();

            if (duracionMin.HasValue)
                query = query.Where(f => f.Length >= duracionMin);

            if (duracionMax.HasValue)
                query = query.Where(f => f.Length <= duracionMax);

            if (anio.HasValue)
                query = query.Where(f => f.ReleaseYear == anio);

            var films = await query.OrderBy(f => f.Title).ToListAsync();
            return View(films);
        }

        // Actores por pelicula
        public async Task<IActionResult> ActoresPorPelicula(string? titulo)
        {
            ViewData["Titulo"] = titulo;

            if (string.IsNullOrWhiteSpace(titulo))
                return View(new List<Actor>());

            var actores = await _context.Actors
                .Where(a => a.FilmActors.Any(fa => fa.Film.Title.ToLower().Contains(titulo.ToLower())))
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToListAsync();

            return View(actores);
        }

        // Filtros combinados
        public async Task<IActionResult> Buscar(string? titulo, string? categoria, int? anio)
        {
            ViewData["Titulo"] = titulo;
            ViewData["Categoria"] = categoria;
            ViewData["Anio"] = anio;
            ViewData["Categorias"] = new SelectList(
                await _context.Categories.OrderBy(c => c.Name).ToListAsync(), "Name", "Name", categoria);

            var query = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(titulo))
                query = query.Where(f => f.Title.ToLower().Contains(titulo.ToLower()));

            if (!string.IsNullOrWhiteSpace(categoria))
                query = query.Where(f => f.FilmCategories.Any(fc => fc.Category.Name.ToLower() == categoria.ToLower()));

            if (anio.HasValue)
                query = query.Where(f => f.ReleaseYear == anio);

            var films = await query.OrderBy(f => f.Title).ToListAsync();
            return View(films);
        }

        private bool FilmExists(int id)
        {
            return _context.Films.Any(e => e.FilmId == id);
        }
    }
}
