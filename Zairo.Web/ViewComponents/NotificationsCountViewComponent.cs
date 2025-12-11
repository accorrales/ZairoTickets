using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.Features.Support.Queries;
using Zairo.Infrastructure.Auth;

namespace Zairo.Web.ViewComponents;
public class NotificationsCountViewComponent : ViewComponent
{
    private readonly IMediator _mediator;
    private readonly UserManager<ZairoUser> _um;

    public NotificationsCountViewComponent(IMediator mediator, UserManager<ZairoUser> um)
    { _mediator = mediator; _um = um; }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!User.Identity?.IsAuthenticated ?? true) return View(0);
        var idStr = _um.GetUserId(HttpContext.User);
        var id = Guid.Parse(idStr!);
        var list = await _mediator.Send(new GetMyNotificationsQuery(id, OnlyPending: true));
        return View(list.Count);
    }
}
