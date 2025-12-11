using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.Features.Support.Commands;
using Zairo.Application.Features.Support.Queries;
using Zairo.Infrastructure.Auth;

namespace Zairo.Web.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly IMediator _mediator;
    private readonly UserManager<ZairoUser> _userManager;

    public NotificationsController(IMediator mediator, UserManager<ZairoUser> userManager)
    { _mediator = mediator; _userManager = userManager; }

    private Guid GetUserId()
    {
        var s = _userManager.GetUserId(User);
        return Guid.Parse(s!);
    }

    // /Notifications?pending=true
    public async Task<IActionResult> Index(bool pending = true)
    {
        var vm = await _mediator.Send(new GetMyNotificationsQuery(GetUserId(), OnlyPending: pending));
        ViewBag.OnlyPending = pending;
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(Guid id)
    {
        var ok = await _mediator.Send(new MarkNotificationAsAttendedCommand(id, GetUserId()));
        TempData[ok ? "ok" : "err"] = ok ? "Notificación atendida." : "No se pudo marcar.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAll()
    {
        var n = await _mediator.Send(new MarkAllMyNotificationsAsAttendedCommand(GetUserId()));
        TempData["ok"] = $"{n} notificaciones atendidas.";
        return RedirectToAction(nameof(Index));
    }
}
