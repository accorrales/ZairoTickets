using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.Features.Support.Queries;

namespace Zairo.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IMediator _mediator;
        public DashboardController(IMediator mediator) => _mediator = mediator;

        public async Task<IActionResult> Index()
        {
            var vm = await _mediator.Send(new GetAdminDashboardQuery());
            return View(vm);
        }
    }
}
