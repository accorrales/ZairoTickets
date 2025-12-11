using FluentValidation;
using Zairo.Application.DTOs.Support;

public class SupportCategoryFormDtoValidator : AbstractValidator<SupportCategoryFormDto>
{
    public SupportCategoryFormDtoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido.")
            .MaximumLength(120);

        // Si se completa uno, ambos son obligatorios y > 0
        RuleFor(x => x.HorasRespuesta)
            .Must((dto, hr) => (hr == null && dto.HorasResolucion == null) || (hr > 0 && dto.HorasResolucion > 0))
            .WithMessage("Si defines SLA, ambas horas deben ser mayores a 0.");
    }
}
