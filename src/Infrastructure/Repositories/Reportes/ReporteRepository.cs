using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Reportes.Domain.Aggregates;
using EsperaGo.Modules.Reportes.Domain.Enums;
namespace EsperaGo.Infrastructure.Repositories.Reportes;
public class ReporteRepository : IReporteRepository
{
    private readonly EsperaGoDbContext _context;
    public ReporteRepository(EsperaGoDbContext context) { _context = context; }
    public async Task<Reporte?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => await _context.Set<Reporte>().FindAsync(id, ct);
    public async Task<IEnumerable<Reporte>> ObtenerTodosAsync(TipoReporte? tipo = null, CancellationToken ct = default)
    {
        var q = _context.Set<Reporte>().AsQueryable();
        if (tipo.HasValue) q = q.Where(r => r.Tipo == tipo.Value);
        return await q.ToListAsync(ct);
    }
    public async Task AgregarAsync(Reporte reporte, CancellationToken cancellationToken = default)
    {
        await _context.Set<Reporte>().AddAsync(reporte, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task ActualizarAsync(Reporte reporte, CancellationToken cancellationToken = default)
    {
        _context.Set<Reporte>().Update(reporte);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
