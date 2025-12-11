using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Events;

public class Evento
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public DateTimeOffset FechaInicio { get; set; }
    public DateTimeOffset FechaFin { get; set; }
    public string? UbicacionPublica { get; set; }
    public string? UbicacionSecreta { get; set; }
    public int Aforo { get; set; }
    public bool EsU18 { get; set; }
    public bool Es18Mas { get; set; }
    public bool Activo { get; set; } = true;
    public string? ImagenUrl { get; set; }
    public ICollection<TicketTier> Tiers { get; set; } = new List<TicketTier>();
}
