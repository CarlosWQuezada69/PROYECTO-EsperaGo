using FluentValidation;
using EsperaGo.Application.Commands.Escritorios;

namespace EsperaGo.Application.Validators.Escritorios
{
    public class CrearEscritorioCommandValidator : AbstractValidator<CrearEscritorioCommand>
    {
        public CrearEscritorioCommandValidator()
        {
            RuleFor(c => c.Nombre).NotEmpty().MaximumLength(100);
            RuleFor(c => c.Nivel).NotEmpty().MaximumLength(50);
            RuleFor(c => c.Categoria).NotEmpty().MaximumLength(50);
            RuleFor(c => c.EmpleadoId).NotEmpty();
            RuleFor(c => c.SucursalId).NotEmpty();
            RuleFor(c => c.ServicioId).NotEmpty();
        }
    }
}
