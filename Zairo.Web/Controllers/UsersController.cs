using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zairo.Infrastructure.Auth;
using Zairo.Web.ViewModels.Users;

// 👇 OJO: ajustá IdentityRole<Guid> si usás otro tipo de rol (por ejemplo ZairoRole)

namespace Zairo.Web.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<ZairoUser> _userManager;
    private readonly RoleManager<ZairoRole> _roleManager;

    public UsersController(
        UserManager<ZairoUser> userManager,
        RoleManager<ZairoRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // LISTA DE USUARIOS
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.Email)
            .ToListAsync();

        var vm = new List<AdminUserListVm>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            vm.Add(new AdminUserListVm(
                u.Id,
                u.Email ?? "",
                u.UserName,
                string.Join(", ", roles)
            ));
        }

        return View(vm);
    }

    // EDITAR ROLES (GET)
    public async Task<IActionResult> EditRoles(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        var allRoles = await _roleManager.Roles
            .OrderBy(r => r.Name)
            .ToListAsync();

        var userRoles = await _userManager.GetRolesAsync(user);

        var vm = new AdminUserEditRolesVm
        {
            Id = user.Id,
            Email = user.Email ?? "",
            UserName = user.UserName
        };

        foreach (var role in allRoles)
        {
            vm.Roles.Add(new RoleCheckboxItem
            {
                Name = role.Name ?? "",
                Selected = userRoles.Contains(role.Name!)
            });
        }

        return View(vm);
    }

    // EDITAR ROLES (POST)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRoles(AdminUserEditRolesVm model)
    {
        var user = await _userManager.FindByIdAsync(model.Id.ToString());
        if (user == null) return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        var selectedRoles = model.Roles
            .Where(r => r.Selected)
            .Select(r => r.Name)
            .ToList();

        var toAdd = selectedRoles.Except(currentRoles).ToList();
        var toRemove = currentRoles.Except(selectedRoles).ToList();

        if (toAdd.Any())
        {
            var resultAdd = await _userManager.AddToRolesAsync(user, toAdd);
            if (!resultAdd.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "No se pudieron agregar algunos roles.");
                return View(model);
            }
        }

        if (toRemove.Any())
        {
            var resultRemove = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!resultRemove.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "No se pudieron quitar algunos roles.");
                return View(model);
            }
        }

        TempData["Success"] = "Roles actualizados.";
        return RedirectToAction(nameof(Index));
    }

    // ELIMINAR USUARIO
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            TempData["Error"] = "Usuario no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        // Evitar que el admin se borre a sí mismo
        var currentIdStr = _userManager.GetUserId(User);
        if (Guid.TryParse(currentIdStr, out var currentId) && currentId == user.Id)
        {
            TempData["Error"] = "No puedes eliminar tu propio usuario.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Usuario eliminado." : "No se pudo eliminar el usuario.";

        return RedirectToAction(nameof(Index));
    }
}
