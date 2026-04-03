using Hermandad.BackEnd.Core.Domain.Models;

namespace Hermandad.BackEnd.Core.Domain.Services
{
    /// <summary>
    /// Interfaz del servicio de hermanos
    /// </summary>
    public interface IHermanoService
    {
        /// <summary>
        /// Obtiene hermanos paginados con búsqueda opcional
        /// </summary>
        Task<PagedResult<HermanoModel>> GetPagedAsync(PagedQuery query);
        /// <summary>
        /// Obtiene un hermano por su identificador
        /// </summary>
        Task<HermanoModel> GetByIdAsync(int id);
        /// <summary>
        /// Crea un nuevo hermano
        /// </summary>
        Task<HermanoModel> CreateAsync(HermanoModel model);
        /// <summary>
        /// Actualiza los datos de un hermano
        /// </summary>
        Task UpdateAsync(HermanoModel model);
        /// <summary>
        /// Elimina lógicamente un hermano
        /// </summary>
        Task DeleteAsync(int id);
    }
}