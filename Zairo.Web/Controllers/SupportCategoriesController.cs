using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zairo.Application.DTOs.Support;

[Authorize(Roles = "Admin")]
public class SupportCategoriesController : Controller
{
    private readonly IMediator _mediator;
    public SupportCategoriesController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
    {
        var list = await _mediator.Send(new ListSupportCategoriesQuery());
        return View(list);
    }

    public IActionResult Create() => View(new SupportCategoryFormDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupportCategoryFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _mediator.Send(new CreateSupportCategoryCommand(dto));
        TempData["Success"] = "Categoría creada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var dto = await _mediator.Send(new GetSupportCategoryFormQuery(id));
        if (dto is null) return NotFound();
        return View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SupportCategoryFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _mediator.Send(new UpdateSupportCategoryCommand(dto));
        TempData["Success"] = "Categoría actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _mediator.Send(new DeleteSupportCategoryCommand(id));
            TempData["Success"] = "Categoría eliminada.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
