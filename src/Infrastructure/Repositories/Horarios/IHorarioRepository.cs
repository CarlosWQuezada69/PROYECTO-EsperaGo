using EsperaGo.Modules.Horarios.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Horarios;
public interface IHorarioRepository
{
    Task<Horario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Horario>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default);
    Task<IEnumerable<Horario>> ObtenerPorDiaAsync(string diaSemana, CancellationToken ct = default);
    Task AgregarAsync(Horario horario, CancellationToken ct = default);
    Task ActualizarAsync(Horario horario, CancellationToken ct = default);
}
