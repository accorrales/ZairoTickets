using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public class Notification
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; } // destinatario (ZairoUser.Id)
    public string Tipo { get; set; } = default!;  // p.ej. "TicketAsignado", "CambioEstado", "Login"
    public string Mensaje { get; set; } = default!;
    public string? Link { get; set; }            // deep link a la vista
    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.UtcNow;
    public NotificationState Estado { get; set; } = NotificationState.Pendiente;
}

