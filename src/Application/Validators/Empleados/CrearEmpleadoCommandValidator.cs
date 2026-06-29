using FluentValidation;
using EsperaGo.Application.Commands.Empleados;
using EsperaGo.Modules.Empleados.Domain.ValueObjects;

namespace EsperaGo.Application.Validators.Empleados
{
    public class CrearEmpleadoCommandValidator : AbstractValidator<CrearEmpleadoCommand>
    {
        public CrearEmpleadoCommandValidator()
        {
            RuleFor(c => c.NombreCompleto)
                .NotEmpty().WithMessage("El nombre completo es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio")
                .EmailAddress().WithMessage("Debe ser un correo válido");

            RuleFor(c => c.Telefono)
                .NotEmpty().WithMessage("El teléfono es obligatorio")
                .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres");

            RuleFor(c => c.Especialidad)
                .NotEmpty().WithMessage("La especialidad es obligatoria")
                .MaximumLength(50).WithMessage("La especialidad no puede exceder 50 caracteres");

            RuleFor(c => c.Area)
                .NotEmpty().WithMessage("El área es obligatoria")
                .MaximumLength(50).WithMessage("El área no puede exceder 50 caracteres");

            RuleFor(c => c.SucursalId)
                .NotEmpty().WithMessage("La sucursal es obligatoria");
        }
    }
}
