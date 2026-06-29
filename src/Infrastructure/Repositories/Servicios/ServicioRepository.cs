using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Servicios.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Servicios
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly EsperaGoDbContext _context;

        public ServicioRepository(EsperaGoDbContext context) { _context = context; }

        public async Task<Servicio?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Servicio>().FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<Servicio>> ObtenerTodosAsync(bool? activo = null, CancellationToken cancellationToken = default)
        {
            var q = _context.Set<Servicio>().AsQueryable();
            if (activo.HasValue)
                q = activo.Value ? q.Where(s => s.Activo) : q.Where(s => !s.Activo);
            return await q.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Servicio>> BuscarPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            var lower = nombre.ToLower();
            return await _context.Set<Servicio>()
                .Where(s => s.Informacion.Nombre.ToLower().Contains(lower))
                .ToListAsync(cancellationToken);
        }

        public async Task AgregarAsync(Servicio servicio, CancellationToken cancellationToken = default)
        {
            await _context.Set<Servicio>().AddAsync(servicio, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarAsync(Servicio servicio, CancellationToken cancellationToken = default)
        {
            _context.Set<Servicio>().Update(servicio);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
