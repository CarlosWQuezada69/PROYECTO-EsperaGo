using System;
using MediatR;
using EsperaGo.Application.Commands.Sucursales;
using EsperaGo.Application.DTOs.Sucursales;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;
using EsperaGo.Modules.Sucursales.Domain.Events;
using EsperaGo.Modules.Sucursales.Domain.ValueObjects;
using EsperaGo.Infrastructure.Repositories.Sucursales;

namespace EsperaGo.Application.Handlers.Sucursales
{
    public class CrearSucursalCommandHandler : IRequestHandler<CrearSucursalCommand, Guid>
    {
        private readonly IMediator _mediator;
        private readonly ISucursalRepository _repository;

        public CrearSucursalCommandHandler(IMediator mediator, ISucursalRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task<Guid> Handle(CrearSucursalCommand request, CancellationToken cancellationToken)
        {
            var sucursal = new Sucursal(
                new Nombre(request.Nombre),
                new Direccion(request.Calle, request.Numero, request.Colonia, request.Ciudad),
                new Telefono(request.Telefono),
                request.Principal,
                true);

            await _repository.AgregarAsync(sucursal, cancellationToken);
            await _mediator.Publish(new SucursalCreadaEvent(sucursal.Id, DateTime.UtcNow), cancellationToken);
            return sucursal.Id;
        }
    }

    public class ActualizarSucursalCommandHandler : IRequestHandler<ActualizarSucursalCommand>
    {
        private readonly IMediator _mediator;
        private readonly ISucursalRepository _repository;

        public ActualizarSucursalCommandHandler(IMediator mediator, ISucursalRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(ActualizarSucursalCommand request, CancellationToken cancellationToken)
        {
            var sucursal = await _repository.ObtenerPorIdAsync(request.SucursalId, cancellationToken);
            if (sucursal == null) throw new KeyNotFoundException("Sucursal no encontrada");

            await _repository.ActualizarAsync(sucursal, cancellationToken);
        }
    }

    public class DesactivarSucursalCommandHandler : IRequestHandler<DesactivarSucursalCommand>
    {
        private readonly IMediator _mediator;
        private readonly ISucursalRepository _repository;

        public DesactivarSucursalCommandHandler(IMediator mediator, ISucursalRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(DesactivarSucursalCommand request, CancellationToken cancellationToken)
        {
            var sucursal = await _repository.ObtenerPorIdAsync(request.SucursalId, cancellationToken);
            if (sucursal == null) throw new KeyNotFoundException("Sucursal no encontrada");
            sucursal.CambiarEstado(false);
            await _repository.ActualizarAsync(sucursal, cancellationToken);
            await _mediator.Publish(new EstadoSucursalCambiadoEvent(sucursal.Id, false, DateTime.UtcNow), cancellationToken);
        }
    }

    public class ActivarSucursalCommandHandler : IRequestHandler<ActivarSucursalCommand>
    {
        private readonly IMediator _mediator;
        private readonly ISucursalRepository _repository;

        public ActivarSucursalCommandHandler(IMediator mediator, ISucursalRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(ActivarSucursalCommand request, CancellationToken cancellationToken)
        {
            var sucursal = await _repository.ObtenerPorIdAsync(request.SucursalId, cancellationToken);
            if (sucursal == null) throw new KeyNotFoundException("Sucursal no encontrada");
            sucursal.CambiarEstado(true);
            await _repository.ActualizarAsync(sucursal, cancellationToken);
            await _mediator.Publish(new EstadoSucursalCambiadoEvent(sucursal.Id, true, DateTime.UtcNow), cancellationToken);
        }
    }
}
