using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.DTOs.Support;

public record SupportCategoryListDto(
    Guid Id,
    string Nombre,
    bool Activo,
    int? HorasRespuesta,
    int? HorasResolucion
);

public class SupportCategoryFormDto
{
    public Guid? Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    // SLA (opcional). Si se dejan nulos, no se crea/actualiza SLA.
    public int? HorasRespuesta { get; set; }
    public int? HorasResolucion { get; set; }
}