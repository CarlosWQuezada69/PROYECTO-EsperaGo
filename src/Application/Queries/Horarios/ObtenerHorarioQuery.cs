using MediatR;
using EsperaGo.Application.DTOs.Horarios;
namespace EsperaGo.Application.Queries.Horarios;
public class ObtenerHorarioQuery : IRequest<HorarioDto?> { public Guid HorarioId { get; set; } }
public class ObtenerTodosLosHorariosQuery : IRequest<IEnumerable<HorarioDto>> { public bool? Activo { get; set; } }
public class ObtenerHorariosPorDiaQuery : IRequest<IEnumerable<HorarioDto>> { public string DiaSemana { get; set; } = default!; }
