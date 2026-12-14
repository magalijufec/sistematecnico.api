using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTecnico.DTO;
using SistemaTecnico.Services;

namespace SistemaTecnico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class IncidenciasController : ControllerBase
    {
        private readonly IIncidenciaService _service;

        public IncidenciasController(IIncidenciaService service)
        {
            _service = service;  
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var resultado = await _service.ObtenerPorIdAsync(id);

            if (resultado == null)
                return NotFound("Incidencia no encontrada.");

            return Ok(resultado);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Editar(int id, [FromBody] EditarIncidenciaDto dto)
        {
            var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(usuarioIdClaim, out int usuarioId))
            {
                return Unauthorized("No se pudo identificar al usuario.");
            }

            try
            {
                await _service.EditarAsync(id, dto, usuarioId);

                return Ok(new
                {
                    mensaje = "Incidencia actualizada correctamente."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("pendientes")]
        public async Task<IActionResult> ObtenerPendientes()
        {
            var resultado = await _service.ObtenerPendientesAsync();

            return Ok(resultado);
        }

        [HttpGet("finalizadas")]
        public async Task<IActionResult> ObtenerFinalizadas()
        {
            var resultado = await _service.ObtenerFinalizadasAsync();

            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CrearIncidenciaDto dto)
        {
            await _service.CrearAsync(dto);
            return Ok();
        }

        [HttpPut("{id}/finalizar")]
        public async Task<IActionResult> Finalizar(int id, [FromBody] FinalizarIncidenciaDto dto)
        {
            try
            {
                await _service.FinalizarAsync(id, dto.TrabajoRealizado);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("catalogos")]
        public async Task<IActionResult> ObtenerCatalogos()
        {
            var resultado = await _service.ObtenerCatalogosAsync();

            return Ok(resultado);
        }
    }
}
