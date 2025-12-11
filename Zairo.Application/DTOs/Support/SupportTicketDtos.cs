using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.DTOs.Support;

public class SupportTicketCreateDto
{
    public string Titulo { get; set; } = default!;
    public string Descripcion { get; set; } = default!;
    public Guid CategoriaId { get; set; }
    public SupportTicketPriority Prioridad { get; set; } = SupportTicketPriority.Media;

    // Una URL por línea en el formulario; aquí ya viene separada
    public List<string>? AdjuntosUrls { get; set; }
}

public record SupportTicketListDto(
    Guid Id,
    string Titulo,
    string CategoriaNombre,
    SupportTicketPriority Prioridad,
    SupportTicketStatus Estado,
    DateTimeOffset FechaCreacion,
    DateTimeOffset SlaResolucionDeadline,
    string TiempoRestante // texto listo para mostrar: “1d 03:20”
);
