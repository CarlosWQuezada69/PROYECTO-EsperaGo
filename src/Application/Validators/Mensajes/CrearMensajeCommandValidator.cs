using FluentValidation;
using EsperaGo.Application.Commands.Mensajes;
namespace EsperaGo.Application.Validators.Mensajes;
public class CrearMensajeCommandValidator : AbstractValidator<CrearMensajeCommand>
{
    public CrearMensajeCommandValidator()
    {
        RuleFor(c => c.Contenido).NotEmpty().MaximumLength(500);
        RuleFor(c => c.UsuarioId).NotEmpty();
    }
}
