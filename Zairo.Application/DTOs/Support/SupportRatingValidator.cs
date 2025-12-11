using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.DTOs.Support;
public class SupportRatingCreateValidator : AbstractValidator<SupportRatingCreateDto>
{
    public SupportRatingCreateValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Puntaje).InclusiveBetween(1, 5);
        RuleFor(x => x.Comentario).MaximumLength(1000);
    }
}
