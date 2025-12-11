using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.DTOs.Support;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Validation.Support;

public class SupportStateChangeValidator : AbstractValidator<SupportStateChangeDto>
{
    public SupportStateChangeValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleForEach(x => x.AdjuntosUrls ?? new List<string>())
            .Must(u => Uri.IsWellFormedUriString(u, UriKind.Absolute))
            .WithMessage("Adjunto inválido: URL no válida.");

        RuleFor(x => x.NuevoEstado)
            .IsInEnum()
            .Must(s => s is SupportTicketStatus.Pendiente
                          or SupportTicketStatus.Asignado
                          or SupportTicketStatus.EnProceso
                          or SupportTicketStatus.Resuelto
                          or SupportTicketStatus.Cerrado);
    }
}
