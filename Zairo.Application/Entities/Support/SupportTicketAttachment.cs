using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class SupportTicketAttachment
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public SupportTicket Ticket { get; set; } = default!;

    public Guid? HistoryId { get; set; }      // adjunto asociado a un cambio específico (opcional)
    public SupportTicketHistory? History { get; set; }

    public string Url { get; set; } = default!;  // de momento por URL (subida de archivos la vemos después)
    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.UtcNow;
}

