using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;

namespace Zairo.Application.Features.Events.Queries;

public sealed record GetEventoForEditQuery(Guid Id) : IRequest<EventoFormDto?>;

public sealed class GetEventoForEditHandler : IRequestHandler<GetEventoForEditQuery, EventoFormDto?>
{
    private readonly IEventoReadRepository _repo;

    public GetEventoForEditHandler(IEventoReadRepository repo) => _repo = repo;

    public async Task<EventoFormDto?> Handle(GetEventoForEditQuery request, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null) return null;

        // Mapeo manual a DTO para el formulario (usa datetime-local)
        return new EventoFormDto
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Slug = e.Slug,
            FechaInicioLocal = e.FechaInicio.LocalDateTime,
            FechaFinLocal = e.FechaFin.LocalDateTime,
            UbicacionPublica = e.UbicacionPublica,
            UbicacionSecreta = e.UbicacionSecreta,
            Aforo = e.Aforo,
            EsU18 = e.EsU18,
            Es18Mas = e.Es18Mas,
            Activo = e.Activo,
            ImagenUrl = e.ImagenUrl
        };
    }
}
