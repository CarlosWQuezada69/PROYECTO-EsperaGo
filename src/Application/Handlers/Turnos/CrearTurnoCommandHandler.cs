using System;
using System.Collections.Generic;
using MediatR;
using EsperaGo.Application.Commands.Turnos;
using EsperaGo.Infrastructure.Repositories.Turnos;
using EsperaGo.Modules.Turnos.Domain.Aggregates;
using EsperaGo.Modules.Turnos.Domain.Events;
using EsperaGo.Modules.Turnos.Domain.Enums;

namespace EsperaGo.Application.Handlers.Turnos;

public class CrearTurnoCommandHandler : IRequestHandler<CrearTurnoCommand, Guid>
{
    private readonly IMediator _m;
    private readonly ITurnoRepository _repository;

    public CrearTurnoCommandHandler(IMediator m, ITurnoRepository repository)
    {
        _m = m;
        _repository = repository;
    }

    public async Task<Guid> Handle(CrearTurnoCommand r, CancellationToken ct)
    {
        var t = new Turno(r.Numero, r.SucursalId, r.ServicioId, r.EmpleadoId, r.EscritorioId);
        await _repository.AgregarAsync(t, ct);
        await _m.Publish(new TurnoEvento(t.Id, TipoEventTurno.Creado), ct);
        return t.Id;
    }
}

public class LlamarTurnoCommandHandler : IRequestHandler<LlamarTurnoCommand>
{
    private readonly IMediator _m;
    private readonly ITurnoRepository _repository;

    public LlamarTurnoCommandHandler(IMediator m, ITurnoRepository repository)
    {
        _m = m;
        _repository = repository;
    }

    public async Task Handle(LlamarTurnoCommand r, CancellationToken ct)
    {
        var turno = await _repository.ObtenerPorIdAsync(r.TurnoId, ct);
        if (turno == null) throw new KeyNotFoundException("Turno no encontrado");
        turno.Llamar(r.TurnoId, r.ClienteId);
        await _repository.ActualizarAsync(turno, ct);
        await _m.Publish(new TurnoEvento(turno.Id, TipoEventTurno.Llamado), ct);
    }
}

public class IniciarAtencionTurnoCommandHandler : IRequestHandler<IniciarAtencionTurnoCommand>
{
    private readonly IMediator _m;
    private readonly ITurnoRepository _repository;

    public IniciarAtencionTurnoCommandHandler(IMediator m, ITurnoRepository repository)
    {
        _m = m;
        _repository = repository;
    }

    public async Task Handle(IniciarAtencionTurnoCommand r, CancellationToken ct)
    {
        var turno = await _repository.ObtenerPorIdAsync(r.TurnoId, ct);
        if (turno == null) throw new KeyNotFoundException("Turno no encontrado");
        turno.IniciarAtencion();
        await _repository.ActualizarAsync(turno, ct);
        await _m.Publish(new TurnoEvento(turno.Id, TipoEventTurno.Iniciado), ct);
    }
}

public class FinalizarTurnoCommandHandler : IRequestHandler<FinalizarTurnoCommand>
{
    private readonly IMediator _m;
    private readonly ITurnoRepository _repository;

    public FinalizarTurnoCommandHandler(IMediator m, ITurnoRepository repository)
    {
        _m = m;
        _repository = repository;
    }

    public async Task Handle(FinalizarTurnoCommand r, CancellationToken ct)
    {
        var turno = await _repository.ObtenerPorIdAsync(r.TurnoId, ct);
        if (turno == null) throw new KeyNotFoundException("Turno no encontrado");
        turno.Finalizar();
        await _repository.ActualizarAsync(turno, ct);
        await _m.Publish(new TurnoEvento(turno.Id, TipoEventTurno.Finalizado), ct);
    }
}

public class CancelarTurnoCommandHandler : IRequestHandler<CancelarTurnoCommand>
{
    private readonly IMediator _m;
    private readonly ITurnoRepository _repository;

    public CancelarTurnoCommandHandler(IMediator m, ITurnoRepository repository)
    {
        _m = m;
        _repository = repository;
    }

    public async Task Handle(CancelarTurnoCommand r, CancellationToken ct)
    {
        var turno = await _repository.ObtenerPorIdAsync(r.TurnoId, ct);
        if (turno == null) throw new KeyNotFoundException("Turno no encontrado");
        turno.Cancelar();
        await _repository.ActualizarAsync(turno, ct);
        await _m.Publish(new TurnoEvento(turno.Id, TipoEventTurno.Cancelado), ct);
    }
}

public class MarcarAusenteTurnoCommandHandler : IRequestHandler<MarcarAusenteTurnoCommand>
{
    private readonly IMediator _m;
    private readonly ITurnoRepository _repository;

    public MarcarAusenteTurnoCommandHandler(IMediator m, ITurnoRepository repository)
    {
        _m = m;
        _repository = repository;
    }

    public async Task Handle(MarcarAusenteTurnoCommand r, CancellationToken ct)
    {
        var turno = await _repository.ObtenerPorIdAsync(r.TurnoId, ct);
        if (turno == null) throw new KeyNotFoundException("Turno no encontrado");
        turno.MarcarAusente();
        await _repository.ActualizarAsync(turno, ct);
        await _m.Publish(new TurnoEvento(turno.Id, TipoEventTurno.Ausente), ct);
    }
}
