using FluentValidation;
using EsperaGo.Application.Commands.Sucursales;

namespace EsperaGo.Application.Validators.Sucursales
{
    public class CrearSucursalCommandValidator : AbstractValidator<CrearSucursalCommand>
    {
        public CrearSucursalCommandValidator()
        {
            RuleFor(c => c.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

            RuleFor(c => c.Calle)
                .NotEmpty().WithMessage("La calle es obligatoria")
                .MaximumLength(200).WithMessage("La calle no puede exceder 200 caracteres");

            RuleFor(c => c.Numero)
                .GreaterThan(0).WithMessage("El número debe ser mayor a 0");

            RuleFor(c => c.Colonia)
                .NotEmpty().WithMessage("La colonia es obligatoria")
                .MaximumLength(100).WithMessage("La colonia no puede exceder 100 caracteres");

            RuleFor(c => c.Ciudad)
                .NotEmpty().WithMessage("La ciudad es obligatoria")
                .MaximumLength(100).WithMessage("La ciudad no puede exceder 100 caracteres");

            RuleFor(c => c.Telefono)
                .NotEmpty().WithMessage("El teléfono es obligatorio")
                .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres");
        }
    }
}
