using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Infrastructure.Persistence;

public static class SupportSeeder
{
    public static async Task SeedAsync(ZairoDbContext db, CancellationToken ct = default)
    {
        // Si ya tienes categorías, asumimos que el catálogo está cargado
        if (await db.SupportCategories.AnyAsync(ct)) return;

        // === SLA (horas) ===
        // Nota: en el PDF hay un ejemplo de 30 min (0.5h). Por simplicidad usamos 1h.
        var slaHardware = await EnsureSlaAsync(db, 4, 24, ct); // resp 4h, res 24h
        var slaUsuarioFinal = await EnsureSlaAsync(db, 1, 4, ct); // resp 1h, res 4h

        // === Tags ===
        var tagTeclado = await EnsureTagAsync(db, "Teclado", ct);
        var tagMonitor = await EnsureTagAsync(db, "Monitor", ct);
        var tagImpresora = await EnsureTagAsync(db, "Impresora", ct);
        var tagLaptop = await EnsureTagAsync(db, "Laptop", ct);

        var tagUsuario = await EnsureTagAsync(db, "Creación de usuario", ct);
        var tagPassword = await EnsureTagAsync(db, "Restablecimiento de contraseña", ct);
        var tagCorreo = await EnsureTagAsync(db, "Configuración de correo", ct);
        var tagAccesos = await EnsureTagAsync(db, "Acceso a sistemas", ct);

        // === Especialidades ===
        var spReparacion = await EnsureSpecialtyAsync(db, "Técnico en reparación de equipos", ct);
        var spElectronica = await EnsureSpecialtyAsync(db, "Electrónica básica", ct);
        var spManto = await EnsureSpecialtyAsync(db, "Mantenimiento preventivo y correctivo", ct);

        var spAD = await EnsureSpecialtyAsync(db, "Administración de directorios activos (AD)", ct);
        var spApps = await EnsureSpecialtyAsync(db, "Soporte de aplicaciones empresariales", ct);
        var spSistemas = await EnsureSpecialtyAsync(db, "Administración de sistemas", ct);

        // === Categoría: Hardware ===
        var hardware = new SupportCategory
        {
            Id = Guid.NewGuid(),
            Nombre = "Hardware",
            SlaId = slaHardware.Id
        };
        hardware.Tags.Add(tagTeclado);
        hardware.Tags.Add(tagMonitor);
        hardware.Tags.Add(tagImpresora);
        hardware.Tags.Add(tagLaptop);

        hardware.Especialidades.Add(spReparacion);
        hardware.Especialidades.Add(spElectronica);
        hardware.Especialidades.Add(spManto);

        await db.SupportCategories.AddAsync(hardware, ct);

        // === Categoría: Soporte a Usuario Final ===
        var usuarioFinal = new SupportCategory
        {
            Id = Guid.NewGuid(),
            Nombre = "Soporte a Usuario Final",
            SlaId = slaUsuarioFinal.Id
        };
        usuarioFinal.Tags.Add(tagUsuario);
        usuarioFinal.Tags.Add(tagPassword);
        usuarioFinal.Tags.Add(tagCorreo);
        usuarioFinal.Tags.Add(tagAccesos);

        usuarioFinal.Especialidades.Add(spAD);
        usuarioFinal.Especialidades.Add(spApps);
        usuarioFinal.Especialidades.Add(spSistemas);

        await db.SupportCategories.AddAsync(usuarioFinal, ct);

        await db.SaveChangesAsync(ct);
    }

    private static async Task<Sla> EnsureSlaAsync(ZairoDbContext db, int horasResp, int horasRes, CancellationToken ct)
    {
        var sla = await db.Slas.FirstOrDefaultAsync(
            x => x.HorasRespuesta == horasResp && x.HorasResolucion == horasRes, ct);
        if (sla is not null) return sla;

        sla = new Sla
        {
            Id = Guid.NewGuid(),
            HorasRespuesta = horasResp,
            HorasResolucion = horasRes
        };
        await db.Slas.AddAsync(sla, ct);
        await db.SaveChangesAsync(ct);
        return sla;
    }

    private static async Task<SupportTag> EnsureTagAsync(ZairoDbContext db, string nombre, CancellationToken ct)
    {
        var tag = await db.SupportTags.FirstOrDefaultAsync(t => t.Nombre == nombre, ct);
        if (tag is not null) return tag;

        tag = new SupportTag { Id = Guid.NewGuid(), Nombre = nombre };
        await db.SupportTags.AddAsync(tag, ct);
        await db.SaveChangesAsync(ct);
        return tag;
    }

    private static async Task<TechSpecialty> EnsureSpecialtyAsync(ZairoDbContext db, string nombre, CancellationToken ct)
    {
        var sp = await db.TechSpecialties.FirstOrDefaultAsync(s => s.Nombre == nombre, ct);
        if (sp is not null) return sp;

        sp = new TechSpecialty { Id = Guid.NewGuid(), Nombre = nombre };
        await db.TechSpecialties.AddAsync(sp, ct);
        await db.SaveChangesAsync(ct);
        return sp;
    }
}
