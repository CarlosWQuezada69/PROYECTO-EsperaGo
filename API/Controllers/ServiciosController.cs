using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Servicios;
using EsperaGo.Application.Queries.Servicios;
using EsperaGo.Application.DTOs.Servicios;

namespace API.Controllers.Servicios
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiciosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ServiciosController(IMediator mediator) { _mediator = mediator; }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServicioDto>> Obtener(Guid id)
        {
            var r = await _mediator.Send(new ObtenerServicioQuery { ServicioId = id });
            if (r == null) return NotFound();
            return Ok(r);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServicioDto>>> ObtenerTodos(bool? activo = null)
        {
            return Ok(await _mediator.Send(new ObtenerTodosLosServiciosQuery { Activo = activo }));
        }

        [HttpGet("buscar/nombre/{nombre}")]
        public async Task<ActionResult<IEnumerable<ServicioDto>>> BuscarPorNombre(string nombre)
        {
            return Ok(await _mediator.Send(new BuscarServiciosPorNombreQuery { Nombre = nombre }));
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Crear([FromBody] CrearServicioCommand cmd)
        {
            var id = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(Obtener), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarServicioCommand cmd)
        {
            if (cmd.ServicioId != id) return BadRequest();
            await _mediator.Send(cmd);
            return NoContent();
        }

        [HttpPut("{id}/activar")]
        public async Task<IActionResult> Activar(Guid id)
        {
            await _mediator.Send(new ActivarServicioCommand { ServicioId = id });
            return NoContent();
        }

        [HttpPut("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(Guid id)
        {
            await _mediator.Send(new DesactivarServicioCommand { ServicioId = id });
            return NoContent();
        }
    }
}
