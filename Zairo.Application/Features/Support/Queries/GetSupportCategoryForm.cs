using MediatR;
using Microsoft.EntityFrameworkCore;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.DTOs.Support;

public sealed record GetSupportCategoryFormQuery(Guid Id) : IRequest<SupportCategoryFormDto?>;

public sealed class GetSupportCategoryFormHandler
    : IRequestHandler<GetSupportCategoryFormQuery, SupportCategoryFormDto?>
{
    private readonly IQueryDb _db;
    public GetSupportCategoryFormHandler(IQueryDb db) => _db = db;

    public async Task<SupportCategoryFormDto?> Handle(GetSupportCategoryFormQuery request, CancellationToken ct)
    {
        return await _db.SupportCategories
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new SupportCategoryFormDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                Activo = c.Activo,
                HorasRespuesta = c.SlaId != null ? (int?)c.Sla!.HorasRespuesta : null,
                HorasResolucion = c.SlaId != null ? (int?)c.Sla!.HorasResolucion : null
            })
            .FirstOrDefaultAsync(ct);
    }
}