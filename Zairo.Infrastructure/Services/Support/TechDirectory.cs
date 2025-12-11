using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Infrastructure.Auth;

namespace Zairo.Infrastructure.Services.Support;

public class TechDirectory : ITechDirectory
{
    private readonly UserManager<ZairoUser> _userMgr;

    public TechDirectory(UserManager<ZairoUser> userMgr) => _userMgr = userMgr;

    public async Task<List<TechInfo>> GetTechniciansAsync(CancellationToken ct = default)
    {
        var users = await _userMgr.GetUsersInRoleAsync("Tecnico");
        return users
            .Select(u => new TechInfo(u.Id, u.Email ?? u.UserName ?? u.Id.ToString()))
            .OrderBy(t => t.Display)
            .ToList();
    }
}
