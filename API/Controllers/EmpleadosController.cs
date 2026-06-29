using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Empleados;
using EsperaGo.Application.Queries.Empleados;
using EsperaGo.Application.DTOs.Empleados;

namespace API.Controllers.Empleados
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmpleadosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmpleadoDto>> Obtener(Guid id)
        {
            var empleado = await _mediator.Send(new ObtenerEmpleadoQuery { EmpleadoId = id });
            if (empleado == null) return NotFound();
            return Ok(empleado);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpleadoDto>>> ObtenerTodos(
            bool? activo = null, 
            Guid? sucursalId = null)
        {
            var empleados = await _mediator.Send(new ObtenerTodosEmpleadosQuery { Activo = activo, SucursalId = sucursalId });
            return Ok(empleados);
        }

        [HttpGet("buscar/nombre/{nombre}")]
        public async Task<ActionResult<IEnumerable<EmpleadoDto>>> BuscarPorNombre(string nombre)
        {
            var empleados = await _mediator.Send(new BuscarEmpleadosPorNombreQuery { Nombre = nombre });
            return Ok(empleados);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Crear([FromBody] CrearEmpleadoCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(Obtener), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarEmpleadoCommand command)
        {
            if (command.EmpleadoId != id) return BadRequest();
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpPut("{id}/activar")]
        public async Task<IActionResult> Activar(Guid id)
        {
            await _mediator.Send(new ActivarEmpleadoCommand { EmpleadoId = id });
            return NoContent();
        }

        [HttpPut("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(Guid id)
        {
            await _mediator.Send(new DesactivarEmpleadoCommand { EmpleadoId = id });
            return NoContent();
        }
    }
}
