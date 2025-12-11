using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class SupportTicket
{
    public Guid Id { get; set; }
    public string Titulo { get; set; } = default!;
    public string Descripcion { get; set; } = default!;

    public Guid ClienteId { get; set; } // ZairoUser.Id
    public Guid CategoriaId { get; set; }
    public SupportCategory Categoria { get; set; } = default!;

    public SupportTicketPriority Prioridad { get; set; } = SupportTicketPriority.Media;
    public SupportTicketStatus Estado { get; set; } = SupportTicketStatus.Pendiente;

    public DateTimeOffset FechaCreacion { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? FechaCierre { get; set; }

    // SLA calculados al crear
    public DateTimeOffset SlaRespuestaDeadline { get; set; }
    public DateTimeOffset SlaResolucionDeadline { get; set; }

    // Se completan al cerrar
    public bool? CumplioSlaRespuesta { get; set; }
    public bool? CumplioSlaResolucion { get; set; }

    public SupportTicketRating? Valoracion { get; set; }

    public ICollection<SupportTicketHistory> Historial { get; set; } = new List<SupportTicketHistory>();
    public ICollection<SupportTicketAttachment> Adjuntos { get; set; } = new List<SupportTicketAttachment>();
    public ICollection<SupportTicketAssignment> Asignaciones { get; set; } = new List<SupportTicketAssignment>();
}

