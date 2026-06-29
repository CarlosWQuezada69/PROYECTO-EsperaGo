using EsperaGo.Modules.Mensajes.Domain.Aggregates;
using EsperaGo.Modules.Mensajes.Domain.Enums;
using EsperaGo.Application.DTOs.Mensajes;
namespace EsperaGo.Application.DTOs;
public static class MensajeMappings
{
    public static MensajeDto ToMensajeDto(this Mensaje m) => new(m.Id, m.Contenido, m.Tipo, m.FechaEnvio, m.Leido, m.UsuarioId);
    public static MensajeResponse ToMensajeResponse(this Mensaje m) => new(m.Id, m.Contenido, m.Tipo.ToString(), m.FechaEnvio, m.Leido, m.UsuarioId);
}
