using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Sucursales
{
    public class SucursalRepository : ISucursalRepository
    {
        private readonly EsperaGoDbContext _context;

        public SucursalRepository(EsperaGoDbContext context)
        {
            _context = context;
        }

        public async Task<Sucursal?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Sucursales.FindAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Sucursal>> ObtenerTodosAsync(bool? activo = null, bool? principal = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Sucursales.AsQueryable();

            if (activo.HasValue)
                query = activo.Value ? query.Where(s => s.Activo) : query.Where(s => !s.Activo);

            if (principal.HasValue)
                query = principal.Value ? query.Where(s => s.Principal) : query.Where(s => !s.Principal);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Sucursal>> BuscarPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            var lowerNombre = nombre.ToLower();
            return await _context.Sucursales
                .Where(s => s.Nombre.Valor.ToLower().Contains(lowerNombre))
                .ToListAsync(cancellationToken);
        }

        public async Task AgregarAsync(Sucursal sucursal, CancellationToken cancellationToken = default)
        {
            await _context.Sucursales.AddAsync(sucursal, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarAsync(Sucursal sucursal, CancellationToken cancellationToken = default)
        {
            _context.Sucursales.Update(sucursal);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
