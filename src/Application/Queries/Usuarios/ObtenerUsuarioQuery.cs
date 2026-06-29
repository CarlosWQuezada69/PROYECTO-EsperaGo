using MediatR;
using EsperaGo.Application.DTOs.Usuarios;
namespace EsperaGo.Application.Queries.Usuarios;
public class ObtenerUsuarioQuery : IRequest<UsuarioDto?> { public Guid UsuarioId { get; set; } }
public class ObtenerTodosLosUsuariosQuery : IRequest<IEnumerable<UsuarioDto>> { public bool? Activo { get; set; } }
public class BuscarUsuariosPorNombreQuery : IRequest<IEnumerable<UsuarioDto>> { public string Nombre { get; set; } = default!; }
