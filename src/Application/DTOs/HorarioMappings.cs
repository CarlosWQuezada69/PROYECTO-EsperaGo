using EsperaGo.Modules.Horarios.Domain.Aggregates;
using EsperaGo.Modules.Horarios.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Horarios;
namespace EsperaGo.Application.DTOs;
public static class HorarioMappings
{
    public static HorarioDto ToHorarioDto(this Horario h) => new(h.Id, h.DiaSemana, h.RangoHorario, h.Activo);
    public static HorarioResponse ToHorarioResponse(this Horario h) => new(h.Id, h.DiaSemana, h.RangoHorario.HoraInicio, h.RangoHorario.HoraFin, h.Activo);
}
