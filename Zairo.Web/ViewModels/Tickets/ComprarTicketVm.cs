using System;

namespace Zairo.Web.ViewModels.Tickets;

public class ComprarTicketVm
{
    public Guid TierId { get; set; }

    // Display
    public string EventoNombre { get; set; } = default!;
    public DateTimeOffset EventoFecha { get; set; }

    public string TierNombre { get; set; } = default!;
    public decimal Precio { get; set; }
    public int Cupo { get; set; }
    public int Vendidos { get; set; }
    public bool Disponible { get; set; }
    public bool SoldOut { get; set; }

    // Input
    public int Cantidad { get; set; } = 1;
}
