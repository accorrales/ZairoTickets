using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.DTOs.Support;

namespace Zairo.Application.Validation.Support;

public class SupportTicketCreateValidator : AbstractValidator<SupportTicketCreateDto>
{
    public SupportTicketCreateValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Descripcion).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.CategoriaId).NotEmpty();

        RuleForEach(x => x.AdjuntosUrls ?? new List<string>())
            .Must(u => Uri.IsWellFormedUriString(u, UriKind.Absolute))
            .WithMessage("Adjunto inválido: URL no válida.");
    }
}
