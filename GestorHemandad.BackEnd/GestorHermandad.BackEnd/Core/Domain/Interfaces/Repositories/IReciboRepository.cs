using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Models;

namespace Hermandad.BackEnd.Core.Domain.Repositories
{
    /// <summary>
    /// Interfaz del repositorio de recibos
    /// </summary>
    public interface IReciboRepository
    {
        /// <summary>
        /// Obtiene recibos paginados con búsqueda opcional
        /// </summary>
        /// <param name="query">Parámetros de paginación y búsqueda</param>
        Task<PagedResult<Recibo>> GetPagedAsync(PagedQuery query);
        /// <summary>
        /// Obtiene recibos paginados de un hermano concreto
        /// </summary>
        /// <param name="hermanoId">Identificador del hermano</param>
        /// <param name="query">Parámetros de paginación y búsqueda</param>
        Task<PagedResult<Recibo>> GetPagedByHermanoIdAsync(int hermanoId, PagedQuery query);
        /// <summary>
        /// Obtiene un recibo por su identificador
        /// </summary>
        Task<Recibo> GetByIdAsync(int id);
        /// <summary>
        /// Obtiene todos los recibos de un hermano (sin paginar, para validaciones)
        /// </summary>
        Task<IEnumerable<Recibo>> GetByHermanoIdAsync(int hermanoId);
        /// <summary>
        /// Crea un nuevo recibo
        /// </summary>
        Task<int> CreateAsync(Recibo entity);
        /// <summary>
        /// Actualiza un recibo existente
        /// </summary>
        Task UpdateAsync(Recibo entity);
        /// <summary>
        /// Elimina lógicamente un recibo
        /// </summary>
        Task DeleteAsync(int id);
    }
}