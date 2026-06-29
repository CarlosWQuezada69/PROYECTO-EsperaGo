using FluentValidation;
using EsperaGo.Application.Commands.Clientes;
namespace EsperaGo.Application.Validators.Clientes;
public class CrearClienteCommandValidator : AbstractValidator<CrearClienteCommand>
{
    public CrearClienteCommandValidator()
    {
        RuleFor(c => c.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.Telefono).NotEmpty().MaximumLength(20);
    }
}
