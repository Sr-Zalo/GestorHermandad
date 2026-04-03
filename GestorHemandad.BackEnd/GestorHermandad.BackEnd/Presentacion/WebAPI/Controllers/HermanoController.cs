using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hermandad.BackEnd.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HermanoController : ControllerBase
    {
        private readonly IHermanoService _service;

        public HermanoController(IHermanoService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtener hermanos paginados con búsqueda opcional
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] PagedQuery query)
            => Ok(await _service.GetPagedAsync(query));

        /// <summary>
        /// Obtener un hermano por su identificador
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.GetByIdAsync(id));

        /// <summary>
        /// Crear un nuevo hermano
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(HermanoModel model)
            => Ok(await _service.CreateAsync(model));

        /// <summary>
        /// Modificar los datos de un hermano
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(HermanoModel model)
        {
            await _service.UpdateAsync(model);
            return NoContent();
        }

        /// <summary>
        /// Eliminar lógicamente un hermano
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}