namespace Zairo.Application.Entities.Events;

public enum EntradaEstado
{
    Pagada = 1,
    Cancelada = 2
}

public class Entrada
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }
    public Guid EventoId { get; set; }
    public Guid TierId { get; set; }

    public DateTimeOffset FechaCompra { get; set; }
    public string Codigo { get; set; } = default!;
    public EntradaEstado Estado { get; set; } = EntradaEstado.Pagada;

    // Navegación
    public Evento Evento { get; set; } = default!;
    public TicketTier Tier { get; set; } = default!;
}
