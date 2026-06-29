using MediatR;
using EsperaGo.Application.Commands.Escritorios;
using EsperaGo.Infrastructure.Repositories.Escritorios;
using EsperaGo.Modules.Escritorios.Domain.Aggregates;
using EsperaGo.Modules.Escritorios.Domain.Events;
using EsperaGo.Modules.Escritorios.Domain.ValueObjects;

namespace EsperaGo.Application.Handlers.Escritorios
{
    public class CrearEscritorioCommandHandler : IRequestHandler<CrearEscritorioCommand, Guid>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;

        public CrearEscritorioCommandHandler(IMediator m, IEscritorioRepository repository)
        {
            _m = m;
            _repository = repository;
        }

        public async Task<Guid> Handle(CrearEscritorioCommand r, CancellationToken ct)
        {
            var e = new Escritorio(new Informacion(r.Nombre, r.Descripcion, r.Ubicacion), new Nivel(r.Nivel), new Categoria(r.Categoria), r.EmpleadoId, r.SucursalId, r.ServicioId);
            await _repository.AgregarAsync(e, ct);
            await _m.Publish(new EscritorioCreadoEvent(e.Id, DateTime.UtcNow), ct);
            return e.Id;
        }
    }

    public class ActualizarEscritorioCommandHandler : IRequestHandler<ActualizarEscritorioCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public ActualizarEscritorioCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(ActualizarEscritorioCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            if (r.Nombre is not null || r.Descripcion is not null || r.Ubicacion is not null)
            {
                var nombre = r.Nombre ?? e.Informacion.Nombre;
                var descripcion = r.Descripcion ?? e.Informacion.Descripcion;
                var ubicacion = r.Ubicacion ?? e.Informacion.Ubicacion;
                e.CambiarInformacion(new Informacion(nombre, descripcion, ubicacion));
            }
            if (r.Nivel is not null) e.CambiarNivel(new Nivel(r.Nivel));
            if (r.Categoria is not null) e.CambiarCategoria(new Categoria(r.Categoria));
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }

    public class DesactivarEscritorioCommandHandler : IRequestHandler<DesactivarEscritorioCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public DesactivarEscritorioCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(DesactivarEscritorioCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            e.Desactivar();
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }

    public class ActivarEscritorioCommandHandler : IRequestHandler<ActivarEscritorioCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public ActivarEscritorioCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(ActivarEscritorioCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            e.Activar();
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }

    public class PonerEnDescansoCommandHandler : IRequestHandler<PonerEnDescansoCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public PonerEnDescansoCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(PonerEnDescansoCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            e.Descansar();
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }

    public class QuitarDescansoCommandHandler : IRequestHandler<QuitarDescansoCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public QuitarDescansoCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(QuitarDescansoCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            e.NoDescansar();
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }

    public class MarcarNoDisponibleCommandHandler : IRequestHandler<MarcarNoDisponibleCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public MarcarNoDisponibleCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(MarcarNoDisponibleCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            e.NoDisponible();
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }

    public class MarcarDisponibleCommandHandler : IRequestHandler<MarcarDisponibleCommand>
    {
        private readonly IMediator _m;
        private readonly IEscritorioRepository _repository;
        public MarcarDisponibleCommandHandler(IMediator m, IEscritorioRepository repository) { _m = m; _repository = repository; }
        public async Task Handle(MarcarDisponibleCommand r, CancellationToken ct)
        {
            var e = await _repository.ObtenerPorIdAsync(r.EscritorioId, ct) ?? throw new KeyNotFoundException("Escritorio no encontrado");
            e.Disponible();
            await _repository.ActualizarAsync(e, ct);
            await _m.Publish(r, ct);
        }
    }
}
