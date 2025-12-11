using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.DTOs.Events;
using Zairo.Application.Entities.Events;
using Zairo.Application.Features.Tiers.Commands;
using Zairo.Application.Features.Tiers.Queries;

namespace Zairo.Web.Controllers;

public class TiersController : Controller
{
    private readonly IMediator _mediator;
    public TiersController(IMediator mediator) => _mediator = mediator;

    // GET: /Tiers?eventoId=...
    public async Task<IActionResult> Index(Guid eventoId)
    {
        var list = await _mediator.Send(new GetTiersByEventoQuery(eventoId));
        ViewBag.EventoId = eventoId;
        return View(list);
    }

    // GET: /Tiers/Create?eventoId=...
    public IActionResult Create(Guid eventoId)
    {
        var vm = new TierFormDto
        {
            EventoId = eventoId,
            Orden = 1
        };
        ViewBag.EventoId = eventoId;
        return View(vm);
    }

    // POST: /Tiers/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TierFormDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.EventoId = model.EventoId;
            return View(model);
        }

        try
        {
            var id = await _mediator.Send(new CreateTierCommand(model));
            TempData["ok"] = "Tier creado.";
            return RedirectToAction(nameof(Index), new { eventoId = model.EventoId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.EventoId = model.EventoId;
            return View(model);
        }
    }

    // GET: /Tiers/Edit/{id}
    public async Task<IActionResult> Edit(Guid id)
    {
        var vm = await _mediator.Send(new GetTierForEditQuery(id));
        if (vm is null) return NotFound();
        ViewBag.EventoId = vm.EventoId;
        return View(vm);
    }

    // POST: /Tiers/Edit
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TierFormDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.EventoId = model.EventoId;
            return View(model);
        }

        try
        {
            var ok = await _mediator.Send(new EditTierCommand(model));
            if (!ok) return NotFound();
            TempData["ok"] = "Tier actualizado.";
            return RedirectToAction(nameof(Index), new { eventoId = model.EventoId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.EventoId = model.EventoId;
            return View(model);
        }
    }

    // POST: /Tiers/Delete/{id}?eventoId=...
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid eventoId)
    {
        try
        {
            var ok = await _mediator.Send(new DeleteTierCommand(id));
            TempData["ok"] = ok ? "Tier eliminado." : "Tier no encontrado.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["err"] = ex.Message; // e.g., no se puede borrar si tiene ventas
        }
        return RedirectToAction(nameof(Index), new { eventoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Open(Guid id, Guid eventoId)
    {
        try
        {
            await _mediator.Send(new SetTierEstadoCommand(id, TierEstado.Abierto));
            TempData["ok"] = "Tier abierto.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["err"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { eventoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(Guid id, Guid eventoId)
    {
        await _mediator.Send(new SetTierEstadoCommand(id, TierEstado.Cerrado));
        TempData["ok"] = "Tier cerrado.";
        return RedirectToAction(nameof(Index), new { eventoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkSoldOut(Guid id, Guid eventoId)
    {
        try
        {
            await _mediator.Send(new SetTierEstadoCommand(id, TierEstado.Agotado));
            TempData["ok"] = "Tier marcado como agotado.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["err"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { eventoId });
    }
}
