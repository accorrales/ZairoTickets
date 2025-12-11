using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;

namespace Zairo.Application.Features.Events.Commands;

public sealed record EditEventoCommand(EventoFormDto Data) : IRequest<bool>;

public sealed class EditEventoHandler : IRequestHandler<EditEventoCommand, bool>
{
    private readonly IEventoReadRepository _read;
    private readonly IEventoWriteRepository _write;

    public EditEventoHandler(IEventoReadRepository read, IEventoWriteRepository write)
    {
        _read = read;
        _write = write;
    }

    public async Task<bool> Handle(EditEventoCommand request, CancellationToken ct)
    {
        var d = request.Data;
        if (d.Id is null) return false;

        var e = await _read.GetByIdAsync(d.Id.Value, ct);
        if (e is null) return false;

        if (await _read.SlugExistsAsync(d.Slug, d.Id, ct))
            throw new InvalidOperationException("El slug ya existe.");

        e.Nombre = d.Nombre;
        e.Slug = d.Slug;

        e.FechaInicio = new DateTimeOffset(DateTime.SpecifyKind(d.FechaInicioLocal, DateTimeKind.Local)).ToUniversalTime();
        e.FechaFin = new DateTimeOffset(DateTime.SpecifyKind(d.FechaFinLocal, DateTimeKind.Local)).ToUniversalTime();

        e.UbicacionPublica = d.UbicacionPublica;
        e.UbicacionSecreta = d.UbicacionSecreta;
        e.Aforo = d.Aforo;
        e.EsU18 = d.EsU18;
        e.Es18Mas = d.Es18Mas;
        e.Activo = d.Activo;
        e.ImagenUrl = d.ImagenUrl;

        await _write.UpdateAsync(e, ct);
        await _write.SaveChangesAsync(ct);
        return true;
    }
}
