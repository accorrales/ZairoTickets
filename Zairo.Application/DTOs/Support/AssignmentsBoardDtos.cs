using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.DTOs.Support;

public record AssignmentCardDto(
    Guid TicketId,
    string Titulo,
    string Categoria,
    SupportTicketStatus Estado,
    DateTimeOffset SlaDeadline,
    string RestanteText
);

public record TechColumnDto(Guid TechId, string TechName, Dictionary<DateOnly, List<AssignmentCardDto>> PorDia);
public record AdminBoardDto(Dictionary<Guid, TechColumnDto> Columns);
public record MyBoardDto(Dictionary<DateOnly, List<AssignmentCardDto>> PorDia);
