using System.Linq.Expressions;
using MediatR;
using EsperaGo.Application.DTOs.Turnos;

namespace EsperaGo.Application.Queries.Turnos
{
    public class ObtenerTurnoQuery : IRequest<TurnoDto?>
    {
        public Guid TurnoId { get; set; }
    }

    public class ObtenerTodosLosTurnosQuery : IRequest<IEnumerable<TurnoDto>>
    {
        public bool? Estado { get; set; }
        public Guid? SucursalId { get; set; }
        public Guid? EmpleadoId { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }

    public class BuscarTurnosPorNumeroQuery : IRequest<TurnoDto?>
    {
        public int Numero { get; set; }
    }

    public class ObtenerTurnosAtendiendoQuery : IRequest<IEnumerable<TurnoDto>>
    {
        public Guid? EmpleadoId { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }

    public class ObtenerTurnosPorSucursalQuery : IRequest<IEnumerable<TurnoDto>>
    {
        public Guid SucursalId { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}
