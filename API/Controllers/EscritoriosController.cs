using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Escritorios;
using EsperaGo.Application.Queries.Escritorios;
using EsperaGo.Application.DTOs.Escritorios;

namespace API.Controllers.Escritorios
{
    [ApiController]
    [Route("api/[controller]")]
    public class EscritoriosController : ControllerBase
    {
        private readonly IMediator _m;

        public EscritoriosController(IMediator m) { _m = m; }

        [HttpGet("{id}")]
        public async Task<ActionResult<EscritorioDto>> Obtener(Guid id)
        {
            var r = await _m.Send(new ObtenerEscritorioQuery { EscritorioId = id });
            if (r == null) return NotFound();
            return Ok(r);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EscritorioDto>>> ObtenerTodos(bool? activo = null, bool? disponible = null)
        {
            return Ok(await _m.Send(new ObtenerTodosLosEscritoriosQuery { Activo = activo, Disponible = disponible }));
        }

        [HttpGet("por-sucursal/{sucursalId}")]
        public async Task<ActionResult<IEnumerable<EscritorioDto>>> ObtenerPorSucursal(Guid sucursalId)
        {
            return Ok(await _m.Send(new ObtenerEscritoriosPorSucursalQuery { SucursalId = sucursalId }));
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Crear([FromBody] CrearEscritorioCommand cmd)
        {
            var id = await _m.Send(cmd);
            return CreatedAtAction(nameof(Obtener), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarEscritorioCommand cmd)
        {
            if (cmd.EscritorioId != id) return BadRequest();
            await _m.Send(cmd);
            return NoContent();
        }

        [HttpPut("{id}/activar")]
        public async Task<IActionResult> Activar(Guid id)
        {
            await _m.Send(new ActivarEscritorioCommand { EscritorioId = id });
            return NoContent();
        }

        [HttpPut("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(Guid id)
        {
            await _m.Send(new DesactivarEscritorioCommand { EscritorioId = id });
            return NoContent();
        }

        [HttpPut("{id}/descanso")]
        public async Task<IActionResult> PonerEnDescanso(Guid id)
        {
            await _m.Send(new PonerEnDescansoCommand { EscritorioId = id });
            return NoContent();
        }

        [HttpPut("{id}/no-descanso")]
        public async Task<IActionResult> QuitarDescanso(Guid id)
        {
            await _m.Send(new QuitarDescansoCommand { EscritorioId = id });
            return NoContent();
        }

        [HttpPut("{id}/no-disponible")]
        public async Task<IActionResult> MarcarNoDisponible(Guid id)
        {
            await _m.Send(new MarcarNoDisponibleCommand { EscritorioId = id });
            return NoContent();
        }

        [HttpPut("{id}/disponible")]
        public async Task<IActionResult> MarcarDisponible(Guid id)
        {
            await _m.Send(new MarcarDisponibleCommand { EscritorioId = id });
            return NoContent();
        }
    }
}
