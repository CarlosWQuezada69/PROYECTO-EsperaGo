using MediatR;
using EsperaGo.Application.DTOs.Mensajes;
namespace EsperaGo.Application.Queries.Mensajes;
public class ObtenerMensajeQuery : IRequest<MensajeDto?> { public Guid MensajeId { get; set; } }
public class ObtenerMensajesPorUsuarioQuery : IRequest<IEnumerable<MensajeDto>> { public Guid UsuarioId { get; set; } public bool? Leido { get; set; } }
public class ObtenerTodosLosMensajesQuery : IRequest<IEnumerable<MensajeDto>> { public bool? Leido { get; set; } }
