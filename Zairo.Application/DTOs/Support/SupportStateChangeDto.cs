using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.DTOs.Support;

public class SupportStateChangeDto
{
    public Guid TicketId { get; set; }
    public SupportTicketStatus NuevoEstado { get; set; }
    public string? Observacion { get; set; }

    // URLs de imágenes/evidencias (una por línea en el form; aquí ya viene separada)
    public List<string>? AdjuntosUrls { get; set; }
}