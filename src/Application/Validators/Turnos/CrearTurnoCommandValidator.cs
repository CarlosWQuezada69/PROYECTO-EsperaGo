using FluentValidation;
using EsperaGo.Application.Commands.Turnos;

namespace EsperaGo.Application.Validators.Turnos
{
    public class CrearTurnoCommandValidator : AbstractValidator<CrearTurnoCommand>
    {
        public CrearTurnoCommandValidator()
        {
            RuleFor(c => c.Numero)
                .GreaterThan(0).WithMessage("El número debe ser mayor a 0");

            RuleFor(c => c.SucursalId)
                .NotEmpty().WithMessage("La sucursal es obligatoria");

            RuleFor(c => c.ServicioId)
                .NotEmpty().WithMessage("El servicio es obligatorio");

            RuleFor(c => c.EmpleadoId)
                .NotEmpty().WithMessage("El empleado es obligatorio");

            RuleFor(c => c.EscritorioId)
                .NotEmpty().WithMessage("El escritorio es obligatorio");
        }
    }
}
