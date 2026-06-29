using MediatR;
using EsperaGo.Application.Commands.Servicios;
using EsperaGo.Infrastructure.Repositories.Servicios;
using EsperaGo.Modules.Servicios.Domain.Aggregates;
using EsperaGo.Modules.Servicios.Domain.Events;
using EsperaGo.Modules.Servicios.Domain.ValueObjects;

namespace EsperaGo.Application.Handlers.Servicios
{
    public class CrearServicioCommandHandler : IRequestHandler<CrearServicioCommand, Guid>
    {
        private readonly IMediator _mediator;
        private readonly IServicioRepository _repository;

        public CrearServicioCommandHandler(IMediator mediator, IServicioRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task<Guid> Handle(CrearServicioCommand request, CancellationToken cancellationToken)
        {
            var servicio = new Servicio(new Informacion(request.Nombre, request.Descripcion), new Precio(request.Precio), new Categoria(request.Categoria), request.EmpleadoId);
            await _repository.AgregarAsync(servicio, cancellationToken);
            await _mediator.Publish(new ServicioCreadoEvent(servicio.Id, DateTime.UtcNow), cancellationToken);
            return servicio.Id;
        }
    }

    public class ActualizarServicioCommandHandler : IRequestHandler<ActualizarServicioCommand>
    {
        private readonly IMediator _mediator;
        private readonly IServicioRepository _repository;

        public ActualizarServicioCommandHandler(IMediator mediator, IServicioRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(ActualizarServicioCommand request, CancellationToken cancellationToken)
        {
            var servicio = await _repository.ObtenerPorIdAsync(request.ServicioId, cancellationToken)
                ?? throw new KeyNotFoundException("Servicio no encontrado");

            if (request.Nombre is not null || request.Descripcion is not null)
            {
                var nombre = request.Nombre ?? servicio.Informacion.Nombre;
                var descripcion = request.Descripcion ?? servicio.Informacion.Descripcion;
                servicio.CambiarDescripcion(new Informacion(nombre, descripcion));
            }
            if (request.Precio.HasValue)
                servicio.CambiarPrecio(new Precio(request.Precio.Value));
            if (request.Categoria is not null)
                servicio.CambiarCategoria(new Categoria(request.Categoria));

            await _repository.ActualizarAsync(servicio, cancellationToken);
            await _mediator.Publish(request, cancellationToken);
        }
    }

    public class DesactivarServicioCommandHandler : IRequestHandler<DesactivarServicioCommand>
    {
        private readonly IMediator _mediator;
        private readonly IServicioRepository _repository;

        public DesactivarServicioCommandHandler(IMediator mediator, IServicioRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(DesactivarServicioCommand request, CancellationToken cancellationToken)
        {
            var servicio = await _repository.ObtenerPorIdAsync(request.ServicioId, cancellationToken)
                ?? throw new KeyNotFoundException("Servicio no encontrado");
            servicio.Desactivar();
            await _repository.ActualizarAsync(servicio, cancellationToken);
            await _mediator.Publish(request, cancellationToken);
        }
    }

    public class ActivarServicioCommandHandler : IRequestHandler<ActivarServicioCommand>
    {
        private readonly IMediator _mediator;
        private readonly IServicioRepository _repository;

        public ActivarServicioCommandHandler(IMediator mediator, IServicioRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(ActivarServicioCommand request, CancellationToken cancellationToken)
        {
            var servicio = await _repository.ObtenerPorIdAsync(request.ServicioId, cancellationToken)
                ?? throw new KeyNotFoundException("Servicio no encontrado");
            servicio.Activar();
            await _repository.ActualizarAsync(servicio, cancellationToken);
            await _mediator.Publish(request, cancellationToken);
        }
    }
}
