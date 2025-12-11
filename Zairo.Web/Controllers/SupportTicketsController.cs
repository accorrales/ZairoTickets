using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;
using Zairo.Application.Features.Support.Commands;
using Zairo.Application.Features.Support.Queries;
using Zairo.Infrastructure.Auth;
using Zairo.Infrastructure.Services.Support;

namespace Zairo.Web.Controllers;

[Authorize] // requiere login
public class SupportTicketsController : Controller
{
    private readonly IMediator _mediator;
    private readonly ISupportCategoryReadRepository _cats;
    private readonly UserManager<ZairoUser> _userManager;
    private readonly ITicketReadRepository _ticketRead;
    private readonly ISpecialtyReadRepository _specRead;
    private readonly ITechDirectory _techDirectory;
    public SupportTicketsController(
    IMediator mediator,
    ISupportCategoryReadRepository cats,
    UserManager<ZairoUser> userManager,
    ITicketReadRepository ticketRead,
    ISpecialtyReadRepository specRead,
    ITechDirectory techDirectory)
    {
        _mediator = mediator;
        _cats = cats;
        _userManager = userManager;
        _ticketRead = ticketRead;
        _specRead = specRead;
        _techDirectory = techDirectory;
    }

    private Guid GetUserId()
    {
        var idStr = _userManager.GetUserId(User);
        return Guid.Parse(idStr!);
    }

    // GET: /SupportTickets
    public async Task<IActionResult> Index()
    {
        var clienteId = GetUserId();
        var vm = await _mediator.Send(new ListClientTicketsQuery(clienteId));
        return View(vm);
    }

    // GET: /SupportTickets/Create
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new SupportTicketCreateDto());
    }

    // POST: /SupportTickets/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupportTicketCreateDto model, string? adjuntosMultiline)
    {
        // Parsear textarea (una URL por línea)
        if (!string.IsNullOrWhiteSpace(adjuntosMultiline))
        {
            model.AdjuntosUrls = adjuntosMultiline
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(model);
        }

        try
        {
            var clienteId = GetUserId();
            var id = await _mediator.Send(new CreateSupportTicketCommand(clienteId, model));
            TempData["ok"] = "Ticket creado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadCategoriesAsync();
            return View(model);
        }
    }

    private async Task LoadCategoriesAsync()
    {
        var cats = await _cats.GetAllAsync();
        ViewBag.Categories = cats
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()))
            .ToList();
    }

    // GET: /SupportTickets/Details/{id}
    [Authorize]
    public async Task<IActionResult> Details(Guid id)
    {
        var vm = await _mediator.Send(new GetTicketDetailsQuery(id));
        if (vm is null) return NotFound();

        // Roles del actor
        var esTecnico = User.IsInRole("Tecnico");
        var esAdmin = User.IsInRole("Admin");
        var actorId = GetUserId();
        var esClienteDelTicket = false; // lo calculamos si querés mostrar botones condicionales en la vista (opcional)

        ViewBag.EsTecnico = esTecnico;
        ViewBag.EsAdmin = esAdmin;
        ViewBag.ActorId = actorId;

        var ticket = await _ticketRead.GetByIdAsync(id); // ya lo inyectaste antes
        ViewBag.Rating = ticket?.Valoracion;

        return View(vm);
    }

    // POST: /SupportTickets/ChangeState
    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> ChangeState(SupportStateChangeDto model, string? adjuntosMultiline)
    {
        // Parsear URLs del textarea
        if (!string.IsNullOrWhiteSpace(adjuntosMultiline))
        {
            model.AdjuntosUrls = adjuntosMultiline
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }

        var actorId = GetUserId();
        var esTecnico = User.IsInRole("Tecnico");
        var esAdmin = User.IsInRole("Admin");

        // (opcional) es cliente del ticket → para eso tendríamos que leer el ticket y comparar; por simplicidad:
        var esClienteDelTicket = !esTecnico && !esAdmin; // si no es técnico ni admin, lo tratamos como cliente

        try
        {
            await _mediator.Send(new ChangeTicketStateCommand(actorId, esTecnico, esAdmin, esClienteDelTicket, model));
            TempData["ok"] = "Estado actualizado.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["err"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.TicketId });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Assign(Guid id)
    {
        // Ticket
        var t = await _mediator.Send(new GetTicketDetailsQuery(id));
        if (t is null) return NotFound();
        ViewBag.Ticket = t;

        // Lista de técnicos compatibles (con carga)
        var techs = await _techDirectory.GetTechniciansAsync();
        var catSpecs = await _cats.GetSpecialtiesByCategoryAsync(
            (await _ticketRead.GetByIdAsync(id))!.CategoriaId);

        var catSpecIds = catSpecs.Select(s => s.Id).ToHashSet();

        var opciones = new List<(Guid TechId, string Display, int Load, bool Compatible)>();
        foreach (var te in techs)
        {
            var specs = await _specRead.GetUserSpecialtiesAsync(te.Id);
            var ok = specs.Select(s => s.Id).ToHashSet().Overlaps(catSpecIds);
            var load = await _specRead.GetOpenAssignmentsCountAsync(te.Id);
            opciones.Add((te.Id, te.Display, load, ok));
        }

        ViewBag.Options = opciones
            .OrderByDescending(o => o.Compatible)
            .ThenBy(o => o.Load)
            .ToList();

        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> ManualAssign(Guid ticketId, Guid tecnicoId, string? justificacion)
    {
        var actor = GetUserId();
        try
        {
            await _mediator.Send(new ManualAssignTicketCommand(ticketId, tecnicoId, actor, justificacion));
            TempData["ok"] = "Ticket asignado.";
            return RedirectToAction(nameof(Details), new { id = ticketId });
        }
        catch (InvalidOperationException ex)
        {
            TempData["err"] = ex.Message;
            return RedirectToAction(nameof(Assign), new { id = ticketId });
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> AutoAssign(Guid ticketId)
    {
        var actor = GetUserId();
        var techId = await _mediator.Send(new AutoAssignTicketCommand(ticketId, actor));
        if (techId is null)
            TempData["err"] = "No hay técnicos compatibles para este ticket.";
        else
            TempData["ok"] = "Asignación automática realizada.";

        return RedirectToAction(nameof(Details), new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rate(SupportRatingCreateDto model)
    {
        try
        {
            var ok = await _mediator.Send(new CreateRatingCommand(GetUserId(), model));
            TempData[ok ? "ok" : "err"] = ok ? "¡Gracias por tu valoración!" : "No se pudo registrar la valoración.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["err"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id = model.TicketId });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> All()
    {
        var list = await _ticketRead.ListAllAsync();

        // Proyección a tu DTO de lista (usa lo que ya haces en Index)
        var vm = list.Select(t => new SupportTicketListDto(
            t.Id,
            t.Titulo,
            t.Categoria.Nombre,
            t.Prioridad,
            t.Estado,
            t.FechaCreacion,
            t.SlaResolucionDeadline,
            // muestra tiempo restante en texto como ya haces
            FormatRemaining(t.SlaResolucionDeadline)
        )).ToList();

        ViewBag.EsAdmin = true;      // por si quieres mostrar columnas extra
        ViewBag.ListaScope = "All";  // para marcar la pestaña activa, etc.
        return View("Index", vm);    // reutilizamos la misma vista Index
    }

    // Helper (igual al que uses en Index)
    private static string FormatRemaining(DateTimeOffset deadline)
    {
        var span = deadline - DateTimeOffset.UtcNow;
        if (span < TimeSpan.Zero) span = TimeSpan.Zero;
        return (span.Days > 0 ? $"{span.Days}d " : "") + $"{span.Hours:00}:{span.Minutes:00}";
    }
}
