using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Zairo.Application.DTOs.Support;

public class SupportCategoryFormValidator : AbstractValidator<SupportCategoryFormDto>
{
    public SupportCategoryFormValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(120);
        RuleFor(x => x.HorasRespuesta).GreaterThanOrEqualTo(0).When(x => x.HorasRespuesta.HasValue);
        RuleFor(x => x.HorasResolucion).GreaterThanOrEqualTo(0).When(x => x.HorasResolucion.HasValue);
    }
}
