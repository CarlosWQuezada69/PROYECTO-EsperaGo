using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Turnos;
using EsperaGo.Application.Queries.Turnos;
using EsperaGo.Application.DTOs.Turnos;

namespace API.Controllers.Turnos
{
    [ApiController]
    [Route("api/[controller]")]
    public class TurnosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TurnosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TurnoDto>> Obtener(Guid id)
        {
            var turno = await _mediator.Send(new ObtenerTurnoQuery { TurnoId = id });
            if (turno == null) return NotFound();
            return Ok(turno);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TurnoDto>>> ObtenerTodos(
            bool? estado = null, 
            Guid? sucursalId = null, 
            Guid? empleadoId = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            var turnos = await _mediator.Send(new ObtenerTodosLosTurnosQuery 
            { 
                Estado = estado, 
                SucursalId = sucursalId, 
                EmpleadoId = empleadoId,
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta 
            });
            return Ok(turnos);
        }

        [HttpGet("buscar/numero/{numero}")]
        public async Task<ActionResult<TurnoDto>> BuscarPorNumero(int numero)
        {
            var turno = await _mediator.Send(new BuscarTurnosPorNumeroQuery { Numero = numero });
            if (turno == null) return NotFound();
            return Ok(turno);
        }

        [HttpGet("atendiendo")]
        public async Task<ActionResult<IEnumerable<TurnoDto>>> ObtenerAtendiendo(
            Guid? empleadoId = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            var turnos = await _mediator.Send(new ObtenerTurnosAtendiendoQuery 
            { 
                EmpleadoId = empleadoId, 
                FechaDesde = fechaDesde, 
                FechaHasta = fechaHasta 
            });
            return Ok(turnos);
        }

        [HttpGet("sucursal/{sucursalId}")]
        public async Task<ActionResult<IEnumerable<TurnoDto>>> ObtenerPorSucursal(
            Guid sucursalId,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            var turnos = await _mediator.Send(new ObtenerTurnosPorSucursalQuery 
            { 
                SucursalId = sucursalId, 
                FechaDesde = fechaDesde, 
                FechaHasta = fechaHasta 
            });
            return Ok(turnos);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Crear([FromBody] CrearTurnoCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(Obtener), new { id }, id);
        }

        [HttpPost("{id}/llamar")]
        public async Task<IActionResult> Llamar(Guid id, Guid clienteId)
        {
            await _mediator.Send(new LlamarTurnoCommand { TurnoId = id, ClienteId = clienteId });
            return NoContent();
        }

        [HttpPut("{id}/iniciar-atencion")]
        public async Task<IActionResult> IniciarAtencion(Guid id)
        {
            await _mediator.Send(new IniciarAtencionTurnoCommand { TurnoId = id });
            return NoContent();
        }

        [HttpPut("{id}/finalizar")]
        public async Task<IActionResult> Finalizar(Guid id)
        {
            await _mediator.Send(new FinalizarTurnoCommand { TurnoId = id });
            return NoContent();
        }

        [HttpPut("{id}/cancelar")]
        public async Task<IActionResult> Cancelar(Guid id)
        {
            await _mediator.Send(new CancelarTurnoCommand { TurnoId = id });
            return NoContent();
        }

        [HttpPut("{id}/ausente")]
        public async Task<IActionResult> MarcarAusente(Guid id)
        {
            await _mediator.Send(new MarcarAusenteTurnoCommand { TurnoId = id });
            return NoContent();
        }
    }
}
