using MediatR;
using Microsoft.EntityFrameworkCore;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.DTOs.Support;

public sealed record ListSupportCategoriesQuery() : IRequest<List<SupportCategoryListDto>>;

public sealed class ListSupportCategoriesHandler
    : IRequestHandler<ListSupportCategoriesQuery, List<SupportCategoryListDto>>
{
    private readonly IQueryDb _db;
    public ListSupportCategoriesHandler(IQueryDb db) => _db = db;

    public async Task<List<SupportCategoryListDto>> Handle(ListSupportCategoriesQuery request, CancellationToken ct)
    {
        return await _db.SupportCategories
            .AsNoTracking()
            .OrderBy(c => c.Nombre) // ordenar por la entidad
            .Select(c => new SupportCategoryListDto(
                c.Id,
                c.Nombre,
                c.Activo,
                c.Sla != null ? (int?)c.Sla.HorasRespuesta : null,
                c.Sla != null ? (int?)c.Sla.HorasResolucion : null
            ))
            .ToListAsync(ct);
    }
}
