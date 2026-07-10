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

        // GET: Films/Ejercicios
        public IActionResult Ejercicios() => View();

        // ──────────────────────────────────────────────────────────────────────
        // EJERCICIOS BÁSICOS (1–10)
        // ──────────────────────────────────────────────────────────────────────

        // Ej 1 – 10 primeras películas ordenadas alfabéticamente
        public async Task<IActionResult> Ejercicio01()
        {
            var peliculas = await _context.Films
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 1 – 10 primeras películas ordenadas A–Z";
            return View("Lista", peliculas);
        }

        // Ej 2 – Las 10 primeras registradas (menor ID)
        public async Task<IActionResult> Top10Primeras()
        {
            var peliculas = await _context.Films
                .OrderBy(f => f.FilmId)
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Las 10 primeras registradas (menor ID)";
            return View("Lista", peliculas);
        }

        // Ej 3 – Las 20 películas más largas
        public async Task<IActionResult> Top20MasLargas()
        {
            var peliculas = await _context.Films
                .OrderByDescending(f => f.Length)
                .Take(20)
                .ToListAsync();
            ViewData["Titulo"] = "Las 20 películas más largas";
            return View("Lista", peliculas);
        }

        // Ej 4 – Películas con duración mayor a 120 min
        public async Task<IActionResult> MayorA120()
        {
            var peliculas = await _context.Films
                .Where(f => f.Length > 120)
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas con duración mayor a 120 min";
            return View("Lista", peliculas);
        }

        // Ej 5 – Películas entre 90 y 120 minutos
        public async Task<IActionResult> ByLength()
        {
            var peliculas = await _context.Films
                .Where(f => f.Length >= 90 && f.Length <= 120)
                .OrderBy(f => f.Length)
                .ToListAsync();
            ViewData["Titulo"] = "Películas entre 90 y 120 minutos";
            return View("Lista", peliculas);
        }

        // Ej 6 – Películas cuyo título contiene LOVE
        public async Task<IActionResult> ContieneLove()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.Contains("LOVE"))
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas cuyo título contiene LOVE";
            return View("Lista", peliculas);
        }

        // Ej 7 – Películas cuyo título comienza con A
        public async Task<IActionResult> ComienzaConA()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.StartsWith("A"))
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas cuyo título comienza con A";
            return View("Lista", peliculas);
        }

        // Ej 8 – Películas cuyo título termina con N
        public async Task<IActionResult> TerminaConN()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.EndsWith("N"))
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas cuyo título termina con N";
            return View("Lista", peliculas);
        }

        // Ej 9 – Películas con clasificación PG
        public async Task<IActionResult> ClasificacionPG()
        {
            var peliculas = await _context.Films
                .Where(f => f.Rating == "PG")
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas con clasificación PG";
            return View("Lista", peliculas);
        }

        // Ej 10 – Películas con clasificación PG-13 o R
        public async Task<IActionResult> ClasificacionPG13oR()
        {
            var peliculas = await _context.Films
                .Where(f => f.Rating == "PG-13" || f.Rating == "R")
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas con clasificación PG-13 o R";
            return View("Lista", peliculas);
        }

        // ──────────────────────────────────────────────────────────────────────
        // EJERCICIOS INTERMEDIOS (11–20)
        // ──────────────────────────────────────────────────────────────────────

        // Ej 11 – Películas de categoría Drama
        public async Task<IActionResult> ByCategory()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Drama"))
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas de categoría Drama";
            return View("Lista", peliculas);
        }

        // Ej 12 – Películas de categoría Comedy
        public async Task<IActionResult> PeliculasComedy()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Comedy"))
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas de categoría Comedy";
            return View("Lista", peliculas);
        }

        // Ej 13 – Drama con duración mayor a 100 min
        public async Task<IActionResult> DramaMas100()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Drama") && f.Length > 100)
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas de Drama con más de 100 min";
            return View("Lista", peliculas);
        }

        // Ej 14 – Action ordenadas por duración descendente
        public async Task<IActionResult> ActionPorDuracion()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Action"))
                .OrderByDescending(f => f.Length)
                .ToListAsync();
            ViewData["Titulo"] = "Películas de Action por duración (desc)";
            return View("Lista", peliculas);
        }

        // Ej 15 – Top 5 Horror ordenadas A–Z
        public async Task<IActionResult> Top5Horror()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Horror"))
                .OrderBy(f => f.Title)
                .Take(5)
                .ToListAsync();
            ViewData["Titulo"] = "Top 5 películas de Horror (A–Z)";
            return View("Lista", peliculas);
        }

        // Ej 19 – Costo de reemplazo mayor a $20
        public async Task<IActionResult> CostoReemplazoMayor20()
        {
            var peliculas = await _context.Films
                .Where(f => f.ReplacementCost > 20)
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas con costo de reemplazo mayor a $20";
            return View("Lista", peliculas);
        }

        // Ej 20 – Duración > 100 min y costo de reemplazo < $20
        public async Task<IActionResult> DuracionYCostoMenor20()
        {
            var peliculas = await _context.Films
                .Where(f => f.Length > 100 && f.ReplacementCost < 20)
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas: duración > 100 min y costo < $20";
            return View("Lista", peliculas);
        }

        // ──────────────────────────────────────────────────────────────────────
        // RETOS
        // ──────────────────────────────────────────────────────────────────────

        // Reto – Películas nunca alquiladas
        public async Task<IActionResult> PeliculasSinAlquilar()
        {
            var peliculas = await _context.Films
                .Where(f => !f.Inventories.Any(i => i.Rentals.Any()))
                .OrderBy(f => f.Title)
                .ToListAsync();
            ViewData["Titulo"] = "Películas nunca alquiladas";
            return View("Lista", peliculas);
        }

        // Reto – Las 10 películas más alquiladas
        public async Task<IActionResult> MasAlquiladas()
        {
            var peliculas = await _context.Films
                .OrderByDescending(f => f.Inventories.SelectMany(i => i.Rentals).Count())
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Las 10 películas más alquiladas";
            return View("Lista", peliculas);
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

        // ──────────────────────────────────────────────────────────────────────
        // EJERCICIOS LINQ – ACTIVIDAD
        // ──────────────────────────────────────────────────────────────────────

        // Q1 – Ejercicio 1: ya implementado en Ejercicio01()

        // Q1 – Ejercicio 4: 10 películas cuyo título empiece con la letra A
        public async Task<IActionResult> Ejercicio04()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.StartsWith("A"))
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 4 – Películas cuyo título empieza con A";
            return View("Lista", peliculas);
        }

        // Q2 – Ejercicio 15: 10 películas junto con el nombre de su idioma (Include)
        public async Task<IActionResult> Ejercicio15()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 15 – 10 películas con nombre de idioma";
            return View("ListaConIdioma", peliculas);
        }

        // Q3 – Ejercicio 21: 10 películas de categoría Action
        public async Task<IActionResult> Ejercicio21()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Action"))
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 21 – 10 películas de categoría Action";
            return View("Lista", peliculas);
        }

        // Q3 – Ejercicio 22: 5 películas más largas de la categoría Drama
        public async Task<IActionResult> Ejercicio22()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Drama"))
                .OrderByDescending(f => f.Length)
                .Take(5)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 22 – 5 películas más largas de Drama";
            return View("Lista", peliculas);
        }

        // Q3 – Ejercicio 25: 10 películas de Family ordenadas por título
        public async Task<IActionResult> Ejercicio25()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Family"))
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 25 – 10 películas de Family ordenadas por título";
            return View("Lista", peliculas);
        }

        // Q4 – Ejercicio 31: 10 películas con actor cuyo apellido empiece con S
        public async Task<IActionResult> Ejercicio31()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmActors.Any(fa => fa.Actor.LastName.StartsWith("S")))
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 31 – 10 películas con actor de apellido que empieza con S";
            return View("Lista", peliculas);
        }

        // Q4 – Ejercicio 36: 10 películas de Action con actor cuyo apellido empiece con C
        public async Task<IActionResult> Ejercicio36()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmActors.Any(fa => fa.Actor.LastName.StartsWith("C"))
                         && f.FilmCategories.Any(fc => fc.Category.Name == "Action"))
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 36 – 10 películas de Action con actor de apellido que empieza con C";
            return View("Lista", peliculas);
        }

        // Q4 – Ejercicio 38: 10 películas de Horror con actor cuyo apellido termine con S
        public async Task<IActionResult> Ejercicio38()
        {
            var peliculas = await _context.Films
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Horror")
                         && f.FilmActors.Any(fa => fa.Actor.LastName.EndsWith("S")))
                .Take(10)
                .ToListAsync();
            ViewData["Titulo"] = "Ej. 38 – 10 películas de Horror con actor de apellido que termina con S";
            return View("Lista", peliculas);
        }

        private bool FilmExists(int id)
        {
            return _context.Films.Any(e => e.FilmId == id);
        }
    }
}
