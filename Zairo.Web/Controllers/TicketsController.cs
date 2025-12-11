using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zairo.Application.Entities.Events;
using Zairo.Infrastructure.Auth;
using Zairo.Infrastructure.Persistence;
using Zairo.Web.ViewModels.Tickets;

namespace Zairo.Web.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly ZairoDbContext _db;
    private readonly UserManager<ZairoUser> _userManager;

    public TicketsController(ZairoDbContext db, UserManager<ZairoUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private Guid GetUserId()
    {
        var idStr = _userManager.GetUserId(User);
        return Guid.Parse(idStr!);
    }

    // GET: /Tickets/Comprar?tierId=...
    [HttpGet]
    public async Task<IActionResult> Comprar(Guid tierId)
    {
        var tier = await _db.TicketTiers
            .Include(t => t.Evento)
            .FirstOrDefaultAsync(t => t.Id == tierId);

        if (tier is null) return NotFound();

        var now = DateTimeOffset.UtcNow;

        var soldOut = tier.Vendidos >= tier.Cupo;
        var closed = tier.Estado == TierEstado.Cerrado
                     || tier.Evento.FechaInicio <= now;

        // Disponibilidad
        var disponible =
            tier.Evento.Activo &&
            tier.Estado == TierEstado.Abierto &&
            !soldOut &&
            !closed;

        var vm = new ComprarTicketVm
        {
            TierId = tier.Id,
            EventoNombre = tier.Evento.Nombre,
            EventoFecha = tier.Evento.FechaInicio,
            TierNombre = tier.Nombre,
            Precio = tier.Precio,
            Cupo = tier.Cupo,
            Vendidos = tier.Vendidos,
            Disponible = disponible,
            SoldOut = soldOut
        };

        return View(vm);
    }

    // POST: /Tickets/Comprar  -> CONFIRMAR COMPRA
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Comprar(ComprarTicketVm model)
    {
        var tier = await _db.TicketTiers
            .Include(t => t.Evento)
            .FirstOrDefaultAsync(t => t.Id == model.TierId);

        if (tier is null)
        {
            TempData["err"] = "El tier no existe.";
            return RedirectToAction("Index", "Home");
        }

        var now = DateTimeOffset.UtcNow;
        var soldOut = tier.Vendidos >= tier.Cupo;
        var closed = tier.Estado == TierEstado.Cerrado
                     || tier.Evento.FechaInicio <= now;

        var disponible =
            tier.Evento.Activo &&
            tier.Estado == TierEstado.Abierto &&
            !soldOut &&
            !closed;

        if (!disponible)
        {
            TempData["err"] = "Este tier ya no está disponible.";
            return RedirectToAction("Index", "Home");
        }

        // Validaciones de cantidad
        if (model.Cantidad < 1 || model.Cantidad > 10)
        {
            ModelState.AddModelError(nameof(model.Cantidad), "Cantidad inválida.");
        }

        if (tier.Vendidos + model.Cantidad > tier.Cupo)
        {
            ModelState.AddModelError(nameof(model.Cantidad),
                "No hay suficientes cupos en este tier.");
        }

        if (!ModelState.IsValid)
        {
            // reconstruimos datos para redibujar la vista
            model.EventoNombre = tier.Evento.Nombre;
            model.EventoFecha = tier.Evento.FechaInicio;
            model.TierNombre = tier.Nombre;
            model.Precio = tier.Precio;
            model.Cupo = tier.Cupo;
            model.Vendidos = tier.Vendidos;
            model.Disponible = disponible;
            model.SoldOut = soldOut;
            return View(model);
        }

        // ✅ Registrar entradas
        var userId = GetUserId();

        for (int i = 0; i < model.Cantidad; i++)
        {
            var entrada = new Entrada
            {
                Id = Guid.NewGuid(),
                UsuarioId = userId,
                EventoId = tier.EventoId,
                TierId = tier.Id,
                FechaCompra = now,
                Codigo = Guid.NewGuid().ToString("N")[..12],
                Estado = EntradaEstado.Pagada // Simulado por ahora
            };

            _db.Entradas.Add(entrada);
        }

        tier.Vendidos += model.Cantidad;
        await _db.SaveChangesAsync();

        // En vez de ir directo a MisEntradas, vamos a la página de confirmación
        return RedirectToAction(nameof(Confirmacion), new
        {
            tierId = tier.Id,
            cantidad = model.Cantidad
        });
    }

    // GET: /Tickets/Confirmacion?tierId=...&cantidad=...
    [HttpGet]
    public async Task<IActionResult> Confirmacion(Guid tierId, int cantidad)
    {
        var tier = await _db.TicketTiers
            .Include(t => t.Evento)
            .FirstOrDefaultAsync(t => t.Id == tierId);

        if (tier is null)
        {
            TempData["err"] = "No se encontró la información de la compra.";
            return RedirectToAction("Index", "Home");
        }

        var vm = new ConfirmacionCompraVm
        {
            EventoNombre = tier.Evento.Nombre,
            EventoFecha = tier.Evento.FechaInicio,
            TierNombre = tier.Nombre,
            PrecioUnitario = tier.Precio,
            Cantidad = cantidad
        };

        return View(vm);
    }

    // GET: /Tickets/MisEntradas
    [HttpGet]
    public async Task<IActionResult> MisEntradas()
    {
        var userId = GetUserId();

        var entradas = await _db.Entradas
            .Include(e => e.Evento)
            .Include(e => e.Tier)
            .Where(e => e.UsuarioId == userId)
            .OrderByDescending(e => e.FechaCompra)
            .ToListAsync();

        var vm = entradas.Select(e => new MisEntradaVm
        {
            Id = e.Id,
            Codigo = e.Codigo,
            EventoNombre = e.Evento.Nombre,
            TierNombre = e.Tier.Nombre,
            Precio = e.Tier.Precio,
            FechaCompra = e.FechaCompra
        }).ToList();

        return View(vm);
    }
}
