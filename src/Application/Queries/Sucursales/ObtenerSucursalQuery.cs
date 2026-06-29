using System.Linq.Expressions;
using MediatR;
using EsperaGo.Application.DTOs.Sucursales;

namespace EsperaGo.Application.Queries.Sucursales
{
    public class ObtenerSucursalQuery : IRequest<SucursalDto?>
    {
        public Guid SucursalId { get; set; }
    }

    public class ObtenerTodasLasSucursalesQuery : IRequest<IEnumerable<SucursalDto>>
    {
        public bool? Activo { get; set; }
        public bool? Principal { get; set; }
    }

    public class BuscarSucursalesPorNombreQuery : IRequest<IEnumerable<SucursalDto>>
    {
        public string Nombre { get; set; } = default!;
    }

    public class ObtenerEmpleadosDeSucursalQuery : IRequest<IEnumerable<Guid>>
    {
        public Guid SucursalId { get; set; }
    }
}
