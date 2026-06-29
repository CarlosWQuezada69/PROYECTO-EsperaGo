using FluentValidation;
using EsperaGo.Application.Commands.Reportes;
namespace EsperaGo.Application.Validators.Reportes;
public class CrearReporteCommandValidator : AbstractValidator<CrearReporteCommand>
{
    public CrearReporteCommandValidator()
    {
        RuleFor(c => c.Nombre).NotEmpty().MaximumLength(100);
    }
}
