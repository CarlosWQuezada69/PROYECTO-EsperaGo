using MediatR;
using EsperaGo.Application.DTOs.Clientes;
namespace EsperaGo.Application.Queries.Clientes;
public class ObtenerClienteQuery : IRequest<ClienteDto?> { public Guid ClienteId { get; set; } }
public class ObtenerTodosLosClientesQuery : IRequest<IEnumerable<ClienteDto>> { public bool? Activo { get; set; } }
