using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hermandad.BackEnd.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReciboController : ControllerBase
    {
        private readonly IReciboService _service;

        public ReciboController(IReciboService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtener recibos paginados con búsqueda opcional
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] PagedQuery query)
            => Ok(await _service.GetPagedAsync(query));

        /// <summary>
        /// Obtener recibos paginados de un hermano
        /// </summary>
        [HttpGet("hermano/{hermanoId}")]
        public async Task<IActionResult> GetByHermano(int hermanoId, [FromQuery] PagedQuery query)
            => Ok(await _service.GetPagedByHermanoIdAsync(hermanoId, query));

        /// <summary>
        /// Obtener un recibo por su identificador
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.GetByIdAsync(id));

        /// <summary>
        /// Crear un nuevo recibo
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(ReciboModel model)
            => Ok(await _service.CreateAsync(model));

        /// <summary>
        /// Modificar un recibo existente
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(ReciboModel model)
        {
            await _service.UpdateAsync(model);
            return NoContent();
        }

        /// <summary>
        /// Eliminar lógicamente un recibo
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}