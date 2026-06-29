using System.Collections.Generic;
using System.Threading.Tasks;
using EsperaGo.Modules.Empleados.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Empleados
{
    public interface IEmpleadoRepository
    {
        Task<Empleado?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Empleado>> ObtenerTodosAsync(bool? activo = null, Guid? sucursalId = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Empleado>> BuscarPorNombreAsync(string nombre, CancellationToken cancellationToken = default);
    Task AgregarAsync(Empleado empleado, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Empleado empleado, CancellationToken cancellationToken = default);
    }
}
