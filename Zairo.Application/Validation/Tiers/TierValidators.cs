using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.DTOs.Events;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Validation.Tiers;

public sealed class TierFormValidator : AbstractValidator<TierFormDto>
{
    public TierFormValidator()
    {
        RuleFor(x => x.EventoId).NotEmpty();
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Precio).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Cupo).GreaterThan(0);
        RuleFor(x => x.Vendidos).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Orden).GreaterThan(0);

        // Si ambas fechas vienen, Abre < Cierra
        RuleFor(x => x)
            .Must(x => !x.AbreLocal.HasValue || !x.CierraLocal.HasValue || x.AbreLocal.Value < x.CierraLocal.Value)
            .WithMessage("La fecha de apertura debe ser menor que la fecha de cierre.");

        // Si marcan 'Abierto', no debería estar vendido el 100% (la regla dura se refuerza en los Commands)
        RuleFor(x => x)
            .Must(x => x.Estado != TierEstado.Abierto || x.Vendidos < x.Cupo)
            .WithMessage("No puede estar 'Abierto' si los vendidos alcanzan el cupo.");
    }
}
