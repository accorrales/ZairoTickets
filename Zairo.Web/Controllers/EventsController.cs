using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.DTOs.Events;
using Zairo.Application.Features.Events.Commands;
using Zairo.Application.Features.Events.Queries;

namespace Zairo.Web.Controllers;

public class EventsController : Controller
{
    private readonly IMediator _mediator;
    public EventsController(IMediator mediator) => _mediator = mediator;

    // GET: /Events
    public async Task<IActionResult> Index()
    {
        var list = await _mediator.Send(new GetAllEventosQuery());
        return View(list);
    }

    // GET: /Events/Create
    public IActionResult Create()
    {
        var vm = new EventoFormDto
        {
            FechaInicioLocal = DateTime.Now.AddDays(30),
            FechaFinLocal = DateTime.Now.AddDays(30).AddHours(6),
            Es18Mas = true,
            Activo = true
        };
        return View(vm);
    }

    // POST: /Events/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventoFormDto model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            var id = await _mediator.Send(new CreateEventoCommand(model));
            TempData["ok"] = "Evento creado.";
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (InvalidOperationException ex) // slug duplicado u otras reglas de negocio
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Events/Edit/{id}
    public async Task<IActionResult> Edit(Guid id)
    {
        var vm = await _mediator.Send(new GetEventoForEditQuery(id));
        if (vm is null) return NotFound();
        return View(vm);
    }

    // POST: /Events/Edit
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EventoFormDto model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            var ok = await _mediator.Send(new EditEventoCommand(model));
            if (!ok) return NotFound();
            TempData["ok"] = "Evento actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // POST: /Events/Delete/{id}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _mediator.Send(new DeleteEventoCommand(id));
        TempData["ok"] = ok ? "Evento eliminado." : "Evento no encontrado.";
        return RedirectToAction(nameof(Index));
    }
}
