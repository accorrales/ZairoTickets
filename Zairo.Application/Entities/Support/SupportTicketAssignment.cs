using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class SupportTicketAssignment
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public SupportTicket Ticket { get; set; } = default!;

    public Guid TecnicoId { get; set; } // ZairoUser.Id
    public DateTimeOffset FechaAsignacion { get; set; } = DateTimeOffset.UtcNow;
    public SupportAssignMethod Metodo { get; set; }
    public string? Justificacion { get; set; }
}

