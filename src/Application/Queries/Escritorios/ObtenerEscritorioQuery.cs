using MediatR;
using EsperaGo.Application.DTOs.Escritorios;

namespace EsperaGo.Application.Queries.Escritorios
{
    public class ObtenerEscritorioQuery : IRequest<EscritorioDto?> { public Guid EscritorioId { get; set; } }
    public class ObtenerTodosLosEscritoriosQuery : IRequest<IEnumerable<EscritorioDto>> { public bool? Activo { get; set; } public bool? Disponible { get; set; } }
    public class ObtenerEscritoriosPorSucursalQuery : IRequest<IEnumerable<EscritorioDto>> { public Guid SucursalId { get; set; } }
}
