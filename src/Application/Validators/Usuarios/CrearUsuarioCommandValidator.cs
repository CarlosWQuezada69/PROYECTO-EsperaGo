using FluentValidation;
using EsperaGo.Application.Commands.Usuarios;
namespace EsperaGo.Application.Validators.Usuarios;
public class CrearUsuarioCommandValidator : AbstractValidator<CrearUsuarioCommand>
{
    public CrearUsuarioCommandValidator()
    {
        RuleFor(c => c.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.Rol).NotEmpty().MaximumLength(50);
    }
}
