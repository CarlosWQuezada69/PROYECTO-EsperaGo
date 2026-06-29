using FluentValidation;
using EsperaGo.Application.Commands.Pantallas;
namespace EsperaGo.Application.Validators.Pantallas;
public class CrearPantallaCommandValidator : AbstractValidator<CrearPantallaCommand>
{
    public CrearPantallaCommandValidator()
    {
        RuleFor(c => c.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(c => c.SucursalId).NotEmpty();
    }
}
