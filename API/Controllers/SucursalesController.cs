using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Sucursales;
using EsperaGo.Application.Queries.Sucursales;
using EsperaGo.Application.DTOs.Sucursales;

namespace API.Controllers.Sucursales
{
    [ApiController]
    [Route("api/[controller]")]
    public class SucursalesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SucursalesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SucursalDto>> Obtener(Guid id)
        {
            var sucursal = await _mediator.Send(new ObtenerSucursalQuery { SucursalId = id });
            if (sucursal == null) return NotFound();
            return Ok(sucursal);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SucursalDto>>> ObtenerTodos(
            bool? activo = null, 
            bool? principal = null)
        {
            var sucursales = await _mediator.Send(new ObtenerTodasLasSucursalesQuery { Activo = activo, Principal = principal });
            return Ok(sucursales);
        }

        [HttpGet("buscar/nombre/{nombre}")]
        public async Task<ActionResult<IEnumerable<SucursalDto>>> BuscarPorNombre(string nombre)
        {
            var sucursales = await _mediator.Send(new BuscarSucursalesPorNombreQuery { Nombre = nombre });
            return Ok(sucursales);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Crear([FromBody] CrearSucursalCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(Obtener), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarSucursalCommand command)
        {
            if (command.SucursalId != id) return BadRequest();
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpPut("{id}/activar")]
        public async Task<IActionResult> Activar(Guid id)
        {
            await _mediator.Send(new ActivarSucursalCommand { SucursalId = id });
            return NoContent();
        }

        [HttpPut("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(Guid id)
        {
            await _mediator.Send(new DesactivarSucursalCommand { SucursalId = id });
            return NoContent();
        }
    }
}
