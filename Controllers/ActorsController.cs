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
    public class ActorsController : Controller
    {
        private readonly SakilaContext _context;

        public ActorsController(SakilaContext context)
        {
            _context = context;
        }

        // GET: Actors/Ejercicios
        public IActionResult Ejercicios() => View();

        // GET: Actors
        public async Task<IActionResult> Index()
        {
            return View(await _context.Actors.ToListAsync());
        }

        // GET: Actors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var actor = await _context.Actors.FirstOrDefaultAsync(m => m.ActorId == id);
            if (actor == null) return NotFound();
            return View(actor);
        }

        // GET: Actors/Create
        [Authorize(Roles = "Administrador,Operador")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Operador")]
        public async Task<IActionResult> Create([Bind("ActorId,FirstName,LastName,LastUpdate")] Actor actor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(actor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        // GET: Actors/Edit/5
        [Authorize(Roles = "Administrador,Operador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var actor = await _context.Actors.FindAsync(id);
            if (actor == null) return NotFound();
            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Operador")]
        public async Task<IActionResult> Edit(int id, [Bind("ActorId,FirstName,LastName,LastUpdate")] Actor actor)
        {
            if (id != actor.ActorId) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(actor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ActorExists(actor.ActorId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        // GET: Actors/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var actor = await _context.Actors.FirstOrDefaultAsync(m => m.ActorId == id);
            if (actor == null) return NotFound();
            return View(actor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor != null) _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ──────────────────────────────────────────────────────────────────────
        // EJERCICIOS
        // ──────────────────────────────────────────────────────────────────────

        // Ejercicio 11 – 5 actores siguientes después del primero, ordenados por apellido
        //public async Task<IActionResult> Ejercicio11()
        //{
        //    var actores = await _context.Actors
        //        .OrderBy(a => a.LastName)
        //        .Skip(1)
        //        .Take(5)
        //        .ToListAsync();
        //    return View("Index", actores);
        //}

        // Ejercicio 12 – 5 actores cuyos nombres empiecen con N o terminen con N
        //public async Task<IActionResult> Ejercicio12()
        //{
        //    var actores = await _context.Actors
        //        .Where(a => a.FirstName.StartsWith("N") || a.FirstName.EndsWith("N"))
        //        .Take(5)
        //        .ToListAsync();
        //    return View("Index", actores);
        //}

        // Ejercicio 13 – 10 actores cuyos apellidos empiecen con la letra S
        //public async Task<IActionResult> Ejercicio13()
        //{
        //    var actores = await _context.Actors
        //        .Where(a => a.LastName.StartsWith("S"))
        //        .Take(10)
        //        .ToListAsync();
        //    return View("Index", actores);
        //}

        // Ejercicio 14 – 5 actores cuyos nombres contengan la cadena JO
        //public async Task<IActionResult> Ejercicio14()
        //{
        //    var actores = await _context.Actors
        //        .Where(a => a.FirstName.Contains("JO"))
        //        .Take(5)
        //        .ToListAsync();
        //    return View("Index", actores);
        //}

        // ──────────────────────────────────────────────────────────────────────
        // RETOS
        // ──────────────────────────────────────────────────────────────────────

        // Reto 21 – Los 10 actores con más películas registradas
        public async Task<IActionResult> Top10Actores()
        {
            var result = await _context.Actors
                .Select(a => new ActorEstadistica
                {
                    ActorId = a.ActorId,
                    NombreCompleto = a.FirstName + " " + a.LastName,
                    CantidadPeliculas = a.FilmActors.Count()
                })
                .OrderByDescending(x => x.CantidadPeliculas)
                .Take(10)
                .ToListAsync();

            ViewData["Titulo"] = "Los 10 actores con más películas";
            return View("Top10Actores", result);
        }

        // Reto 22 – Todas las películas donde participa un actor específico
        public async Task<IActionResult> PeliculasPorActor(string? nombre, string? apellido)
        {
            ViewData["Nombre"] = nombre;
            ViewData["Apellido"] = apellido;

            if (string.IsNullOrWhiteSpace(nombre) && string.IsNullOrWhiteSpace(apellido))
                return View("PeliculasPorActor", new List<Film>());

            var films = await _context.Films
                .Where(f => f.FilmActors.Any(fa =>
                    (string.IsNullOrWhiteSpace(nombre) || fa.Actor.FirstName.ToLower().Contains(nombre.ToLower())) &&
                    (string.IsNullOrWhiteSpace(apellido) || fa.Actor.LastName.ToLower().Contains(apellido.ToLower()))
                ))
                .OrderBy(f => f.Title)
                .ToListAsync();

            return View("PeliculasPorActor", films);
        }

        // Reto 30 – El actor que aparece en más películas
        public async Task<IActionResult> ActorMasPeliculas()
        {
            var result = await _context.Actors
                .Select(a => new ActorEstadistica
                {
                    ActorId = a.ActorId,
                    NombreCompleto = a.FirstName + " " + a.LastName,
                    CantidadPeliculas = a.FilmActors.Count()
                })
                .OrderByDescending(x => x.CantidadPeliculas)
                .Take(1)
                .ToListAsync();

            ViewData["Titulo"] = "El actor con más películas";
            return View("Top10Actores", result);
        }

        private bool ActorExists(int id)
        {
            return _context.Actors.Any(e => e.ActorId == id);
        }
    }
}
