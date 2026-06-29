using FluentValidation;
using EsperaGo.Application.Commands.Horarios;
namespace EsperaGo.Application.Validators.Horarios;
public class CrearHorarioCommandValidator : AbstractValidator<CrearHorarioCommand>
{
    public CrearHorarioCommandValidator()
    {
        RuleFor(c => c.DiaSemana).NotEmpty().MaximumLength(20);
        RuleFor(c => c.HoraInicio).LessThan(c => c.HoraFin).WithMessage("HoraInicio debe ser anterior a HoraFin");
    }
}
