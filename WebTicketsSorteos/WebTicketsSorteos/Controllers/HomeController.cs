using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTicketsSorteos.Models;
using WebTicketsSorteos.Data; // 👈 para AppDbContext

namespace WebTicketsSorteos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db; //

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // Ejemplo: traer los últimos 20 tickets (ajusta al DbSet que tengas)
            var tickets = await _db.Tickets
                                   .OrderByDescending(t => t.FechaCompra)
                                   .Take(20)
                                   .ToListAsync();

            return View(tickets); // puedes crear una vista o devolver JSON
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        [HttpGet("/insertar-prueba")]
        public async Task<IActionResult> InsertarPrueba()
        {
            var nuevoTicket = new Ticket
            {
                FechaCompra = DateTime.UtcNow,
                NumeroTicket = new Random().Next(1000, 5000)
            };

            _db.Tickets.Add(nuevoTicket);
            await _db.SaveChangesAsync();

            return Ok($"Ticket insertado con ID: {nuevoTicket.Id}");
        }
    }
}
