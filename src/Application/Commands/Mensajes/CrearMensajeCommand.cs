using MediatR;
using EsperaGo.Modules.Mensajes.Domain.Enums;
namespace EsperaGo.Application.Commands.Mensajes;
public class CrearMensajeCommand : IRequest<Guid>
{
    public string Contenido { get; set; } = default!;
    public TipoMensaje Tipo { get; set; }
    public Guid UsuarioId { get; set; }
}
public class MarcarMensajeLeidoCommand : IRequest { public Guid MensajeId { get; set; } }
