using FluentValidation;
using EsperaGo.Application.Commands.Empleados;

namespace EsperaGo.Application.Validators.Empleados
{
    public class ActualizarEmpleadoCommandValidator : AbstractValidator<ActualizarEmpleadoCommand>
    {
        public ActualizarEmpleadoCommandValidator()
        {
            RuleFor(c => c.NombreCompleto)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.NombreCompleto)).WithMessage("El nombre completo es obligatorio")
                .MaximumLength(100).When(c => !string.IsNullOrEmpty(c.NombreCompleto));

            RuleFor(c => c.Email)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Email)).WithMessage("El correo electrónico es obligatorio")
                .EmailAddress().When(c => !string.IsNullOrEmpty(c.Email));

            RuleFor(c => c.Telefono)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Telefono)).WithMessage("El teléfono es obligatorio")
                .MaximumLength(20).When(c => !string.IsNullOrEmpty(c.Telefono));

            RuleFor(c => c.Especialidad)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Especialidad)).WithMessage("La especialidad es obligatoria")
                .MaximumLength(50).When(c => !string.IsNullOrEmpty(c.Especialidad));

            RuleFor(c => c.Area)
                .NotEmpty().When(c => !string.IsNullOrEmpty(c.Area)).WithMessage("El área es obligatoria")
                .MaximumLength(50).When(c => !string.IsNullOrEmpty(c.Area));
        }
    }
}
