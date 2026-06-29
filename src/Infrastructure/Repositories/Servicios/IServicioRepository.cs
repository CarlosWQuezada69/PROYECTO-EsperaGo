using EsperaGo.Modules.Servicios.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Servicios
{
    public interface IServicioRepository
    {
        Task<Servicio?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Servicio>> ObtenerTodosAsync(bool? activo = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Servicio>> BuscarPorNombreAsync(string nombre, CancellationToken cancellationToken = default);
        Task AgregarAsync(Servicio servicio, CancellationToken cancellationToken = default);
        Task ActualizarAsync(Servicio servicio, CancellationToken cancellationToken = default);
    }
}
