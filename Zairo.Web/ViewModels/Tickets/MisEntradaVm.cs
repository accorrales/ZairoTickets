using System;

namespace Zairo.Web.ViewModels.Tickets;

public class MisEntradaVm
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = default!;
    public string EventoNombre { get; set; } = default!;
    public string TierNombre { get; set; } = default!;
    public decimal Precio { get; set; }
    public DateTimeOffset FechaCompra { get; set; }
}
