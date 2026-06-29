using MediatR;
using EsperaGo.Application.DTOs.Servicios;

namespace EsperaGo.Application.Queries.Servicios
{
    public class ObtenerServicioQuery : IRequest<ServicioDto?> { public Guid ServicioId { get; set; } }
    public class ObtenerTodosLosServiciosQuery : IRequest<IEnumerable<ServicioDto>> { public bool? Activo { get; set; } }
    public class BuscarServiciosPorNombreQuery : IRequest<IEnumerable<ServicioDto>> { public string Nombre { get; set; } = default!; }
}
