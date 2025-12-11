using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Entities.Support;

public enum SupportTicketStatus
{
    Pendiente = 0,
    Asignado = 1,
    EnProceso = 2,
    Resuelto = 3,
    Cerrado = 4
}

public enum SupportTicketPriority
{
    Baja = 0,
    Media = 1,
    Alta = 2,
    Critica = 3
}

public enum SupportAssignMethod
{
    Automatico = 0,
    Manual = 1
}

public enum NotificationState
{
    Pendiente = 0,
    Atendida = 1
}
