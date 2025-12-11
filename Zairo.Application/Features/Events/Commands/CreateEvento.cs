using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Features.Events.Commands;

public sealed record CreateEventoCommand(EventoFormDto Data) : IRequest<Guid>;

public sealed class CreateEventoHandler : IRequestHandler<CreateEventoCommand, Guid>
{
    private readonly IEventoReadRepository _read;
    private readonly IEventoWriteRepository _write;

    public CreateEventoHandler(IEventoReadRepository read, IEventoWriteRepository write)
    {
        _read = read;
        _write = write;
    }

    public async Task<Guid> Handle(CreateEventoCommand request, CancellationToken ct)
    {
        var d = request.Data;

        // Unicidad de slug
        if (await _read.SlugExistsAsync(d.Slug, null, ct))
            throw new InvalidOperationException("El slug ya existe.");

        // Convertir desde datetime-local (hora local del usuario) a DateTimeOffset
        var inicio = new DateTimeOffset(DateTime.SpecifyKind(d.FechaInicioLocal, DateTimeKind.Local)).ToUniversalTime();
        var fin = new DateTimeOffset(DateTime.SpecifyKind(d.FechaFinLocal, DateTimeKind.Local)).ToUniversalTime();

        var entity = new Evento
        {
            Id = Guid.NewGuid(),
            Nombre = d.Nombre,
            Slug = d.Slug,
            FechaInicio = inicio,
            FechaFin = fin,
            UbicacionPublica = d.UbicacionPublica,
            UbicacionSecreta = d.UbicacionSecreta,
            Aforo = d.Aforo,
            EsU18 = d.EsU18,
            Es18Mas = d.Es18Mas,
            Activo = d.Activo,
            ImagenUrl = d.ImagenUrl
        };

        await _write.AddAsync(entity, ct);
        await _write.SaveChangesAsync(ct);

        return entity.Id;
    }
}
