using System.Collections.Generic;
using System.Threading.Tasks;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Sucursales
{
    public interface ISucursalRepository
    {
        Task<Sucursal?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Sucursal>> ObtenerTodosAsync(bool? activo = null, bool? principal = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Sucursal>> BuscarPorNombreAsync(string nombre, CancellationToken cancellationToken = default);
    Task AgregarAsync(Sucursal sucursal, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Sucursal sucursal, CancellationToken cancellationToken = default);
    }
}
