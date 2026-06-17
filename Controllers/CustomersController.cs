using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Data;
using SakilaApp.Models;

namespace SakilaApp.Controllers
{
    [Authorize(Roles = "Administrador,Supervisor")]
    public class CustomersController : Controller
    {
        private readonly SakilaContext _context;

        public CustomersController(SakilaContext context)
        {
            _context = context;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Customers
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            // Reto 9 – cantidad total de clientes registrados
            ViewBag.TotalClientes = clientes.Count;

            return View(clientes);
        }

        // GET: Customers/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Customers.FindAsync(id);
            if (cliente != null)
            {
                try
                {
                    _context.Customers.Remove(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "No se puede eliminar el cliente porque tiene alquileres o pagos asociados.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Customers/Ejercicios
        public IActionResult Ejercicios() => View();

        // ──────────────────────────────────────────────────────────────────────
        // RETOS
        // ──────────────────────────────────────────────────────────────────────

        // Reto 10 – Clientes cuyo apellido contenga una cadena específica
        public async Task<IActionResult> ClientesPorApellido(string? apellido)
        {
            ViewData["Apellido"] = apellido;

            if (string.IsNullOrWhiteSpace(apellido))
                return View(new List<Customer>());

            var clientes = await _context.Customers
                .Where(c => c.LastName.ToLower().Contains(apellido.ToLower()))
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            return View(clientes);
        }

        // Reto 11 – Ciudades pertenecientes a un país determinado
        public async Task<IActionResult> CiudadesPorPais(string? pais)
        {
            ViewData["Pais"] = pais;

            if (string.IsNullOrWhiteSpace(pais))
                return View(new List<City>());

            var ciudades = await _context.Cities
                .Include(c => c.Country)
                .Where(c => c.Country.Country1.ToLower().Contains(pais.ToLower()))
                .OrderBy(c => c.City1)
                .ToListAsync();

            return View(ciudades);
        }

        // Reto 12 – Los 10 clientes con mayor cantidad de alquileres
        public async Task<IActionResult> ClientesMasAlquileres()
        {
            var resultado = await _context.Customers
                .Where(c => c.Rentals.Count() > 20)
                .Select(c => new ClienteAlquiler
                {
                    CustomerId = c.CustomerId,
                    NombreCompleto = c.FirstName + " " + c.LastName,
                    Email = c.Email,
                    CantidadAlquileres = c.Rentals.Count()
                })
                .OrderByDescending(x => x.CantidadAlquileres)
                .Take(10)
                .ToListAsync();

            return View(resultado);
        }
    }
}
