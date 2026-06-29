using EsperaGo.Modules.Horarios.Domain.ValueObjects;
namespace EsperaGo.Application.DTOs.Horarios;
public record HorarioDto(Guid Id, string DiaSemana, RangoHorario RangoHorario, bool Activo);
public record HorarioResponse(Guid Id, string DiaSemana, DateTime HoraInicio, DateTime HoraFin, bool Activo);
