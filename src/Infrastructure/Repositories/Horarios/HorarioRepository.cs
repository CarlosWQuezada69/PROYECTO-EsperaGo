using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Horarios.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Horarios;
public class HorarioRepository : IHorarioRepository
{
    private readonly EsperaGoDbContext _context;
    public HorarioRepository(EsperaGoDbContext context) { _context = context; }
    public async Task<Horario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => await _context.Set<Horario>().FindAsync(id, ct);
    public async Task<IEnumerable<Horario>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default)
    {
        var q = _context.Set<Horario>().AsQueryable();
        if (activo.HasValue) q = activo.Value ? q.Where(h => h.Activo) : q.Where(h => !h.Activo);
        return await q.ToListAsync(ct);
    }
    public async Task<IEnumerable<Horario>> ObtenerPorDiaAsync(string diaSemana, CancellationToken ct = default) =>
        await _context.Set<Horario>().Where(h => h.DiaSemana == diaSemana).ToListAsync(ct);
    public async Task AgregarAsync(Horario horario, CancellationToken ct = default)
    {
        await _context.Set<Horario>().AddAsync(horario, ct);
        await _context.SaveChangesAsync(ct);
    }
    public async Task ActualizarAsync(Horario horario, CancellationToken ct = default)
    {
        _context.Set<Horario>().Update(horario);
        await _context.SaveChangesAsync(ct);
    }
}
