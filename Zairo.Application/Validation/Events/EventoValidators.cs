using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.DTOs.Events;

namespace Zairo.Application.Validation.Events;

public sealed class EventoFormValidator : AbstractValidator<EventoFormDto>
{
    public EventoFormValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("El slug es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.Aforo)
            .GreaterThan(0).WithMessage("El aforo debe ser mayor que cero.");

        RuleFor(x => x.FechaFinLocal)
            .GreaterThan(x => x.FechaInicioLocal)
            .WithMessage("La fecha fin debe ser mayor a la fecha inicio.");

        RuleFor(x => x.ImagenUrl)
            .MaximumLength(500)
            .Must(u => string.IsNullOrWhiteSpace(u) || Uri.IsWellFormedUriString(u, UriKind.Absolute))
            .WithMessage("La URL de la imagen no es válida.");
    }
}
