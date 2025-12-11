using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Events;

public enum TierEstado { Abierto, Cerrado, Agotado }

public class TicketTier
{
    public Guid Id { get; set; }
    public Guid EventoId { get; set; }
    public Evento Evento { get; set; } = default!;

    public string Nombre { get; set; } = default!; // "Tier 1", "Tier 2", ...
    public decimal Precio { get; set; }            // mapea a numeric en PG
    public int Cupo { get; set; }                  // ej. 25
    public int Vendidos { get; set; }              // control de stock
    public TierEstado Estado { get; set; } = TierEstado.Cerrado;
    public int Orden { get; set; }                 // para saber qué tier se abre primero

    public DateTimeOffset? Abre { get; set; }
    public DateTimeOffset? Cierra { get; set; }
}
