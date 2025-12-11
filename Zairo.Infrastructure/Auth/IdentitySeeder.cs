using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;
using Zairo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Zairo.Infrastructure.Auth;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();

        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<ZairoRole>>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ZairoUser>>();

        // 1) Roles base
        string[] roles = new[] { "Admin", "Tecnico", "Cliente" };
        foreach (var r in roles)
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new ZairoRole { Name = r });

        // 2) Usuario admin por defecto
        const string adminEmail = "admin@zairo.local";
        const string adminPass = "Zairo!123"; // cámbiala luego

        var admin = await userMgr.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ZairoUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var created = await userMgr.CreateAsync(admin, adminPass);
            if (!created.Succeeded)
                throw new Exception("Error creando admin: " +
                    string.Join(" | ", created.Errors.Select(e => e.Description)));

            await userMgr.AddToRoleAsync(admin, "Admin");
        }
        // ===== Usuario técnico de prueba =====
        const string techEmail = "tech@zairo.local";
        var tech = await userMgr.FindByEmailAsync(techEmail);
        if (tech is null)
        {
            tech = new ZairoUser
            {
                Id = Guid.NewGuid(),
                UserName = techEmail,
                Email = techEmail,
                EmailConfirmed = true
            };
            var resTech = await userMgr.CreateAsync(tech, "Zairo!123");
            if (!resTech.Succeeded)
                throw new Exception("Error creando técnico: " + string.Join(" | ", resTech.Errors.Select(e => e.Description)));

            await userMgr.AddToRoleAsync(tech, "Tecnico");
        }
        // ... dentro de IdentitySeeder.SeedAsync(IServiceProvider sp)
        var db = scope.ServiceProvider.GetRequiredService<ZairoDbContext>();

        // ... después de crear/obtener el usuario 'tech@zairo.local'
        if (tech is not null)
        {
            async Task AttachSpecAsync(string nombre)
            {
                var spec = await db.TechSpecialties.FirstOrDefaultAsync(s => s.Nombre == nombre);
                if (spec is null) return;

                bool exists = await db.UserSpecialties
                    .AnyAsync(us => us.UserId == tech.Id && us.SpecialtyId == spec.Id);
                if (!exists)
                    db.UserSpecialties.Add(new UserSpecialty { UserId = tech.Id, SpecialtyId = spec.Id });
            }

            // Le damos TODAS las especialidades de ejemplo para que sea compatible con ambas categorías
            await AttachSpecAsync("Técnico en reparación de equipos");
            await AttachSpecAsync("Electrónica básica");
            await AttachSpecAsync("Mantenimiento preventivo y correctivo");

            await AttachSpecAsync("Administración de directorios activos (AD)");
            await AttachSpecAsync("Soporte de aplicaciones empresariales");
            await AttachSpecAsync("Administración de sistemas");

            await db.SaveChangesAsync();
        }
    }
}
