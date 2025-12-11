using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Zairo.Application.Entities.Events;

namespace Zairo.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(ZairoDbContext db, CancellationToken ct = default)
    {
        if (!db.Eventos.Any())
        {
            var ev = new Evento
            {
                Id = Guid.NewGuid(),
                Nombre = "ZAIRO Experience · Demo",
                Slug = "zairo-experience-demo",
                FechaInicio = DateTimeOffset.UtcNow.AddDays(30),
                FechaFin = DateTimeOffset.UtcNow.AddDays(30).AddHours(6),
                UbicacionPublica = "San José, CR",
                Aforo = 1000,
                Es18Mas = true,
                Activo = true
            };

            var t1 = new TicketTier
            {
                Id = Guid.NewGuid(),
                Evento = ev,
                Nombre = "Tier 1",
                Precio = 10000m,
                Cupo = 25,
                Vendidos = 0,
                Estado = TierEstado.Abierto,
                Orden = 1
            };

            var t2 = new TicketTier
            {
                Id = Guid.NewGuid(),
                Evento = ev,
                Nombre = "Tier 2",
                Precio = 12000m,
                Cupo = 50,
                Vendidos = 0,
                Estado = TierEstado.Cerrado,
                Orden = 2
            };

            await db.Eventos.AddAsync(ev, ct);
            await db.TicketTiers.AddRangeAsync(new[] { t1, t2 }, ct); // <-- clave
            await db.SaveChangesAsync(ct);
        }
    }
}

