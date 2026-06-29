using EsperaGo.Modules.Reportes.Domain.Aggregates;
using EsperaGo.Modules.Reportes.Domain.Enums;
namespace EsperaGo.Infrastructure.Repositories.Reportes;
public interface IReporteRepository
{
    Task<Reporte?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Reporte>> ObtenerTodosAsync(TipoReporte? tipo = null, CancellationToken ct = default);
    Task AgregarAsync(Reporte reporte, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Reporte reporte, CancellationToken cancellationToken = default);
}
