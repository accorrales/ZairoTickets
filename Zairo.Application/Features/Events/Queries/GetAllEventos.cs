using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;

namespace Zairo.Application.Features.Events.Queries;

public sealed record GetAllEventosQuery() : IRequest<List<EventoListDto>>;

public sealed class GetAllEventosHandler : IRequestHandler<GetAllEventosQuery, List<EventoListDto>>
{
    private readonly IEventoReadRepository _repo;

    public GetAllEventosHandler(IEventoReadRepository repo) => _repo = repo;

    public async Task<List<EventoListDto>> Handle(GetAllEventosQuery request, CancellationToken ct)
    {
        var list = await _repo.GetAllAsync(ct);

        return list
         .OrderByDescending(e => e.FechaInicio)
         .Select(e => new EventoListDto(
             e.Id,
             e.Nombre,
             e.Slug,
             e.FechaInicio,
             e.FechaFin,
             e.Activo,
             e.ImagenUrl   // <-- NUEVO
         ))
         .ToList();
    }
}
