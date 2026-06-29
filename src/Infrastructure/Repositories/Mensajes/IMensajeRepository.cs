using EsperaGo.Modules.Mensajes.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Mensajes;
public interface IMensajeRepository
{
    Task<Mensaje?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Mensaje>> ObtenerTodosAsync(bool? leido = null, CancellationToken ct = default);
    Task<IEnumerable<Mensaje>> ObtenerPorUsuarioAsync(Guid usuarioId, bool? leido = null, CancellationToken ct = default);
    Task AgregarAsync(Mensaje mensaje, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Mensaje mensaje, CancellationToken cancellationToken = default);
}
