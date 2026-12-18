
using Microsoft.AspNetCore.Mvc;
using BibliotecaUniversitaria.Models;

namespace BibliotecaUniversitaria.Controllers
{
    public class PrestamosController : Controller
    {
        // Almacenamiento temporal en memoria
        private static List<Prestamo> prestamos = new List<Prestamo>();

        // Mostrar listado
        public IActionResult Index(string? buscar)
        {
            var lista = prestamos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                lista = lista.Where(p =>
                    p.Titulo.Contains(buscar,
                    StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.Vencidos = prestamos.Count(p =>
                p.FechaDevolucion.Date < DateTime.Today);

            ViewBag.Buscar = buscar;

            return View(lista.OrderByDescending(p => p.Id).ToList());
        }

        // Mostrar formulario
        [HttpGet]
        public IActionResult Crear()
        {
            var prestamo = new Prestamo
            {
                FechaPrestamo = DateTime.Today,
                FechaDevolucion = DateTime.Today.AddDays(7)
            };

            return View(prestamo);
        }

        // Registrar préstamo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Prestamo prestamo)
        {
            if (!ModelState.IsValid)
            {
                return View(prestamo);
            }

            prestamo.Id = prestamos.Count == 0
                ? 1
                : prestamos.Max(p => p.Id) + 1;

            prestamos.Add(prestamo);

            TempData["Mensaje"] =
                "Préstamo registrado correctamente.";

            return RedirectToAction("Index");
        }
    }
}

