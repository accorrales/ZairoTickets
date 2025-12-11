using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.DTOs.Events;

public record TierListDto(
    Guid Id,
    Guid EventoId,
    string Nombre,
    decimal Precio,
    int Cupo,
    int Vendidos,
    TierEstado Estado,
    int Orden,
    DateTimeOffset? Abre,
    DateTimeOffset? Cierra
);

public class TierFormDto
{
    public Guid? Id { get; set; }
    public Guid EventoId { get; set; }

    public string Nombre { get; set; } = default!;
    public decimal Precio { get; set; }
    public int Cupo { get; set; }
    public int Vendidos { get; set; }   // sólo lectura normalmente, pero lo incluimos para futuras operaciones

    public TierEstado Estado { get; set; } = TierEstado.Cerrado;
    public int Orden { get; set; } = 1;

    // Usaremos DateTime para <input type="datetime-local"> y convertiremos a UTC en handlers
    public DateTime? AbreLocal { get; set; }
    public DateTime? CierraLocal { get; set; }
}
