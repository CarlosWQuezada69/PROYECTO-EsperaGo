using FluentValidation;
using EsperaGo.Application.Commands.Servicios;

namespace EsperaGo.Application.Validators.Servicios
{
    public class CrearServicioCommandValidator : AbstractValidator<CrearServicioCommand>
    {
        public CrearServicioCommandValidator()
        {
            RuleFor(c => c.Nombre).NotEmpty().MaximumLength(100);
            RuleFor(c => c.Precio).GreaterThanOrEqualTo(0);
            RuleFor(c => c.Categoria).NotEmpty().MaximumLength(50);
            RuleFor(c => c.EmpleadoId).NotEmpty();
        }
    }
}
