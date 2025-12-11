using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class SupportTicketRating
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }
    public SupportTicket Ticket { get; set; } = default!;

    public Guid ClienteId { get; set; }     // dueñ@ del ticket
    public int Puntaje { get; set; }        // 1..5
    public string? Comentario { get; set; } // opcional, máx ~1000
    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.UtcNow;
}