using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.Features.Support.Queries;
using Zairo.Infrastructure.Auth;

namespace Zairo.Web.Controllers;

[Authorize]
public class AssignmentsController : Controller
{
    private readonly IMediator _mediator;
    private readonly UserManager<ZairoUser> _userManager;

    public AssignmentsController(IMediator mediator, UserManager<ZairoUser> userManager)
    { _mediator = mediator; _userManager = userManager; }

    private Guid GetUserId()
    {
        var s = _userManager.GetUserId(User);
        return Guid.Parse(s!);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Admin()
    {
        var vm = await _mediator.Send(new GetAdminBoardQuery());
        return View(vm);
    }

    [Authorize(Roles = "Tecnico")]
    public async Task<IActionResult> Mine()
    {
        var vm = await _mediator.Send(new GetMyBoardQuery(GetUserId()));
        return View(vm);
    }
}

