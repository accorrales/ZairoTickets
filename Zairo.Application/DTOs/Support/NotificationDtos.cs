using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.DTOs.Support;

public record NotificationDto(
    Guid Id,
    string Tipo,
    string Mensaje,
    string? Link,
    DateTimeOffset Fecha,
    NotificationState Estado
);
