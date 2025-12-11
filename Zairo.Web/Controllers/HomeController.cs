using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Zairo.Application.Entities.Events;
using Zairo.Infrastructure.Persistence;
using Zairo.Web.Models;
using Zairo.Web.ViewModels.Events;

namespace Zairo.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ZairoDbContext _db;

        public HomeController(ZairoDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTimeOffset.UtcNow;

            // 1) Eventos activos ordenados por fecha
            var eventos = await _db.Eventos
                .Where(e => e.Activo)
                .OrderBy(e => e.FechaInicio)
                .ToListAsync();

            var eventoIds = eventos.Select(e => e.Id).ToList();

            // 2) Todos los tiers de esos eventos
            var tiers = await _db.TicketTiers
                .Where(t => eventoIds.Contains(t.EventoId))
                .OrderBy(t => t.Orden)
                .ToListAsync();

            // 3) Proyección a ViewModel para el Home
            var model = eventos.Select(e =>
            {
                var tiersEvento = tiers
                    .Where(t => t.EventoId == e.Id)
                    .Select(t =>
                    {
                        var disponible =
                            t.Estado == TierEstado.Abierto &&
                            (t.Abre == null || t.Abre <= now) &&
                            (t.Cierra == null || t.Cierra >= now) &&
                            t.Vendidos < t.Cupo;

                        return new PublicTierVm
                        {
                            Id = t.Id,
                            Nombre = t.Nombre,
                            Precio = t.Precio,
                            Cupo = t.Cupo,
                            Vendidos = t.Vendidos,
                            Estado = t.Estado,
                            Abre = t.Abre,
                            Cierra = t.Cierra,
                            Disponible = disponible
                        };
                    })
                    .ToList();

                return new PublicEventVm
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Slug = e.Slug,
                    ImagenUrl = e.ImagenUrl ?? string.Empty,
                    FechaInicio = e.FechaInicio,
                    FechaFin = e.FechaFin,
                    UbicacionPublica = e.UbicacionPublica,
                    Es18Mas = e.Es18Mas,
                    EsU18 = e.EsU18,
                    Tiers = tiersEvento
                };
            }).ToList();

            return View(model);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
