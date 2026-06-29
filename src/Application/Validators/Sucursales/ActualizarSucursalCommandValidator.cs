using FluentValidation;
using EsperaGo.Application.Commands.Sucursales;

namespace EsperaGo.Application.Validators.Sucursales
{
    public class ActualizarSucursalCommandValidator : AbstractValidator<ActualizarSucursalCommand>
    {
        public ActualizarSucursalCommandValidator()
        {
            RuleFor(c => c.Nombre)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Nombre)).WithMessage("El nombre es obligatorio")
                .MaximumLength(100).When(c => !string.IsNullOrEmpty(c.Nombre));

            RuleFor(c => c.Calle)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Calle)).WithMessage("La calle es obligatoria")
                .MaximumLength(200).When(c => !string.IsNullOrEmpty(c.Calle));

            RuleFor(c => c.Numero)
                .GreaterThan(0).When(c => c.Numero.HasValue).WithMessage("El número debe ser mayor a 0");

            RuleFor(c => c.Colonia)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Colonia)).WithMessage("La colonia es obligatoria")
                .MaximumLength(100).When(c => !string.IsNullOrEmpty(c.Colonia));

            RuleFor(c => c.Ciudad)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Ciudad)).WithMessage("La ciudad es obligatoria")
                .MaximumLength(100).When(c => !string.IsNullOrEmpty(c.Ciudad));

            RuleFor(c => c.Telefono)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Telefono)).WithMessage("El teléfono es obligatorio")
                .MaximumLength(20).When(c => !string.IsNullOrEmpty(c.Telefono));
        }
    }
}
