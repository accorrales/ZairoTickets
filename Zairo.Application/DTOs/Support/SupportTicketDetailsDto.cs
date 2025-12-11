using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.DTOs.Support;

public record SupportTicketDetailsDto(
    Guid Id,
    string Titulo,
    string Descripcion,
    string CategoriaNombre,
    SupportTicketPriority Prioridad,
    SupportTicketStatus Estado,
    DateTimeOffset FechaCreacion,
    DateTimeOffset SlaRespuestaDeadline,
    DateTimeOffset SlaResolucionDeadline,
    bool? CumplioSlaRespuesta,
    bool? CumplioSlaResolucion,
    DateTimeOffset? FechaCierre,
    List<SupportTicketDetailsDto.HistoryItem> Historial
)
{
    public record HistoryItem(
        DateTimeOffset Fecha,
        Guid UsuarioId,
        SupportTicketStatus Estado,
        string? Observacion,
        List<string> AdjuntosUrls
    );
}
