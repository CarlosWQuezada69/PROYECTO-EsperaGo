using MediatR;
using EsperaGo.Application.DTOs.Pantallas;
namespace EsperaGo.Application.Queries.Pantallas;
public class ObtenerPantallaQuery : IRequest<PantallaDto?> { public Guid PantallaId { get; set; } }
public class ObtenerTodasLasPantallasQuery : IRequest<IEnumerable<PantallaDto>> { public bool? Activo { get; set; } }
public class ObtenerPantallasPorSucursalQuery : IRequest<IEnumerable<PantallaDto>> { public Guid SucursalId { get; set; } }
