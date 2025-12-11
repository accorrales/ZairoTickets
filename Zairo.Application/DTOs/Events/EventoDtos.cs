using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.DTOs.Events;

public record EventoListDto(
    Guid Id,
    string Nombre,
    string Slug,
    DateTimeOffset FechaInicio,
    DateTimeOffset FechaFin,
    bool Activo,
    string? ImagenUrl   // <-- NUEVO
);

public class EventoFormDto
{
    public Guid? Id { get; set; }

    // Básicos
    public string Nombre { get; set; } = default!;
    public string Slug { get; set; } = default!;

    // Para los inputs <input type="datetime-local">
    public DateTime FechaInicioLocal { get; set; }
    public DateTime FechaFinLocal { get; set; }

    // Datos extra
    public string? UbicacionPublica { get; set; }
    public string? UbicacionSecreta { get; set; }
    public int Aforo { get; set; }

    // Flags
    public bool EsU18 { get; set; }
    public bool Es18Mas { get; set; } = true;
    public bool Activo { get; set; } = true;

    public string? ImagenUrl { get; set; }
}
