using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class SupportTicketHistory
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public SupportTicket Ticket { get; set; } = default!;

    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.UtcNow;
    public Guid UsuarioId { get; set; } // ZairoUser.Id que hizo el cambio
    public SupportTicketStatus Estado { get; set; }
    public string? Observacion { get; set; }

    public ICollection<SupportTicketAttachment> Adjuntos { get; set; } = new List<SupportTicketAttachment>();
}

