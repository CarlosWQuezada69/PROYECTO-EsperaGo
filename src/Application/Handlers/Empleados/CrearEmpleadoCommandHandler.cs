using System;
using MediatR;
using EsperaGo.Application.Commands.Empleados;
using EsperaGo.Application.DTOs.Empleados;
using EsperaGo.Modules.Empleados.Domain.Aggregates;
using EsperaGo.Modules.Empleados.Domain.Events;
using EsperaGo.Modules.Empleados.Domain.ValueObjects;
using EsperaGo.Infrastructure.Repositories.Empleados;

namespace EsperaGo.Application.Handlers.Empleados
{
    public class CrearEmpleadoCommandHandler : IRequestHandler<CrearEmpleadoCommand, Guid>
    {
        private readonly IMediator _mediator;
        private readonly IEmpleadoRepository _repository;

        public CrearEmpleadoCommandHandler(IMediator mediator, IEmpleadoRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task<Guid> Handle(CrearEmpleadoCommand request, CancellationToken cancellationToken)
        {
            var empleado = new Empleado(
                new NombreCompleto(request.NombreCompleto),
                new Correo(request.Email),
                new Telefono(request.Telefono),
                new Especialidad(request.Especialidad),
                new Area(request.Area),
                request.SucursalId);

            await _repository.AgregarAsync(empleado, cancellationToken);
            await _mediator.Publish(new EmpleadoCreadoEvent(empleado.Id, DateTime.UtcNow), cancellationToken);
            return empleado.Id;
        }
    }

    public class ActualizarEmpleadoCommandHandler : IRequestHandler<ActualizarEmpleadoCommand>
    {
        private readonly IMediator _mediator;
        private readonly IEmpleadoRepository _repository;

        public ActualizarEmpleadoCommandHandler(IMediator mediator, IEmpleadoRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(ActualizarEmpleadoCommand request, CancellationToken cancellationToken)
        {
            var empleado = await _repository.ObtenerPorIdAsync(request.EmpleadoId, cancellationToken);
            if (empleado == null) throw new KeyNotFoundException("Empleado no encontrado");

            if (request.NombreCompleto != null)
                empleado = new Empleado(new NombreCompleto(request.NombreCompleto), empleado.Email, empleado.Telefono, empleado.Especialidad, empleado.Area, empleado.SucursalId);

            await _repository.ActualizarAsync(empleado, cancellationToken);
        }
    }

    public class DesactivarEmpleadoCommandHandler : IRequestHandler<DesactivarEmpleadoCommand>
    {
        private readonly IMediator _mediator;
        private readonly IEmpleadoRepository _repository;

        public DesactivarEmpleadoCommandHandler(IMediator mediator, IEmpleadoRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(DesactivarEmpleadoCommand request, CancellationToken cancellationToken)
        {
            var empleado = await _repository.ObtenerPorIdAsync(request.EmpleadoId, cancellationToken);
            if (empleado == null) throw new KeyNotFoundException("Empleado no encontrado");
            empleado.Desactivar();
            await _repository.ActualizarAsync(empleado, cancellationToken);
            await _mediator.Publish(new EstadoEmpleadoCambiadoEvent(empleado.Id, false, DateTime.UtcNow), cancellationToken);
        }
    }

    public class ActivarEmpleadoCommandHandler : IRequestHandler<ActivarEmpleadoCommand>
    {
        private readonly IMediator _mediator;
        private readonly IEmpleadoRepository _repository;

        public ActivarEmpleadoCommandHandler(IMediator mediator, IEmpleadoRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public async Task Handle(ActivarEmpleadoCommand request, CancellationToken cancellationToken)
        {
            var empleado = await _repository.ObtenerPorIdAsync(request.EmpleadoId, cancellationToken);
            if (empleado == null) throw new KeyNotFoundException("Empleado no encontrado");
            empleado.Activar();
            await _repository.ActualizarAsync(empleado, cancellationToken);
            await _mediator.Publish(new EstadoEmpleadoCambiadoEvent(empleado.Id, true, DateTime.UtcNow), cancellationToken);
        }
    }
}
