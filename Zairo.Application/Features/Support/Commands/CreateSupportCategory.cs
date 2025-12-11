using MediatR;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;
using Zairo.Application.Entities.Support;

public sealed record CreateSupportCategoryCommand(SupportCategoryFormDto Dto) : IRequest<Guid>;

public sealed class CreateSupportCategoryHandler
    : IRequestHandler<CreateSupportCategoryCommand, Guid>
{
    private readonly ISupportCategoryWriteRepository _write;
    public CreateSupportCategoryHandler(ISupportCategoryWriteRepository write) => _write = write;

    public async Task<Guid> Handle(CreateSupportCategoryCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        Sla? sla = null;
        if (d.HorasRespuesta.HasValue && d.HorasResolucion.HasValue)
        {
            sla = new Sla
            {
                Id = Guid.NewGuid(),
                HorasRespuesta = d.HorasRespuesta.Value,
                HorasResolucion = d.HorasResolucion.Value,
                Activo = true
            };
        }

        var c = new SupportCategory
        {
            Id = Guid.NewGuid(),
            Nombre = d.Nombre,
            Descripcion = d.Descripcion,
            Activo = d.Activo,
            SlaId = sla?.Id,
            Sla = sla
        };

        await _write.AddAsync(c, ct);
        await _write.SaveChangesAsync(ct);
        return c.Id;
    }
}
