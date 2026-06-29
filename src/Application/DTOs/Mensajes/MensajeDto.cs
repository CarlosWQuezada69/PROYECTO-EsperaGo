using EsperaGo.Modules.Mensajes.Domain.Enums;
namespace EsperaGo.Application.DTOs.Mensajes;
public record MensajeDto(Guid Id, string Contenido, TipoMensaje Tipo, DateTime FechaEnvio, bool Leido, Guid UsuarioId);
public record MensajeResponse(Guid Id, string Contenido, string Tipo, DateTime FechaEnvio, bool Leido, Guid UsuarioId);
