using MediatR;
using Microsoft.EntityFrameworkCore;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;
using Zairo.Application.Entities.Support;

public sealed record UpdateSupportCategoryCommand(SupportCategoryFormDto Dto) : IRequest;

public sealed class UpdateSupportCategoryHandler
    : IRequestHandler<UpdateSupportCategoryCommand>
{
    private readonly IQueryDb _db;
    private readonly ISupportCategoryWriteRepository _write;

    public UpdateSupportCategoryHandler(IQueryDb db, ISupportCategoryWriteRepository write)
    {
        _db = db; _write = write;
    }

    public async Task Handle(UpdateSupportCategoryCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        var c = await _db.SupportCategories
            .Include(x => x.Sla)
            .FirstOrDefaultAsync(x => x.Id == d.Id, ct);

        if (c is null) throw new InvalidOperationException("Categoría no encontrada.");

        c.Nombre = d.Nombre;
        c.Descripcion = d.Descripcion;
        c.Activo = d.Activo;

        var quiereSla = d.HorasRespuesta.HasValue && d.HorasResolucion.HasValue;

        if (quiereSla && c.Sla is null)
        {
            c.Sla = new Sla
            {
                Id = Guid.NewGuid(),
                HorasRespuesta = d.HorasRespuesta!.Value,
                HorasResolucion = d.HorasResolucion!.Value,
                Activo = true
            };
            c.SlaId = c.Sla.Id;
        }
        else if (quiereSla && c.Sla is not null)
        {
            c.Sla!.HorasRespuesta = d.HorasRespuesta!.Value;
            c.Sla.HorasResolucion = d.HorasResolucion!.Value;
        }
        else if (!quiereSla && c.Sla is not null)
        {
            c.Sla = null;
            c.SlaId = null;
        }

        await _write.UpdateAsync(c, ct);
        await _write.SaveChangesAsync(ct);
        // sin return
    }
}

