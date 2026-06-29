using System.Linq.Expressions;
using MediatR;
using EsperaGo.Application.DTOs.Empleados;

namespace EsperaGo.Application.Queries.Empleados
{
    public class ObtenerEmpleadoQuery : IRequest<EmpleadoDto?>
    {
        public Guid EmpleadoId { get; set; }
    }

    public class ObtenerTodosEmpleadosQuery : IRequest<IEnumerable<EmpleadoDto>>
    {
        public bool? Activo { get; set; }
        public Guid? SucursalId { get; set; }
    }

    public class BuscarEmpleadosPorNombreQuery : IRequest<IEnumerable<EmpleadoDto>>
    {
        public string Nombre { get; set; } = default!;
    }

    public class ObtenerSucursalesDeEmpleadoQuery : IRequest<IEnumerable<Guid>>
    {
        public Guid EmpleadoId { get; set; }
    }
}
