using IncidenciasApi.Aplicacion.DTOs;
using IncidenciasApi.Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IncidenciasApi.Presentacion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IncidenciasController : ControllerBase
    {
        private readonly IIncidenciaService _incidenciaService;

        public IncidenciasController(IIncidenciaService incidenciaService)
        {
            _incidenciaService = incidenciaService;
        }

        /// <summary>
        /// Obtiene la lista completa de incidencias registradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<IncidenciaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _incidenciaService.ObtenerTodasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de una incidencia específica por su ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _incidenciaService.ObtenerPorIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva incidencia.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CrearIncidenciaDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var creada = await _incidenciaService.CrearAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
        }

        /// <summary>
        /// Actualiza el título, descripción y estado de una incidencia existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarIncidenciaDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var actualizada = await _incidenciaService.ActualizarAsync(id, request);
            return Ok(actualizada);
        }

        /// <summary>
        /// Elimina una incidencia por su ID.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _incidenciaService.EliminarAsync(id);
            return NoContent();
        }
    }
}
