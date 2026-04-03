using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Models;

namespace Hermandad.BackEnd.Core.Domain.Repositories
{
    /// <summary>
    /// Interfaz del repositorio de hermanos
    /// </summary>
    public interface IHermanoRepository
    {
        /// <summary>
        /// Obtiene hermanos paginados con búsqueda opcional
        /// </summary>
        /// <param name="query">Parámetros de paginación y búsqueda</param>
        Task<PagedResult<Hermano>> GetPagedAsync(PagedQuery query);
        /// <summary>
        /// Obtiene un hermano por su identificador
        /// </summary>
        Task<Hermano> GetByIdAsync(int id);
        /// <summary>
        /// Crea un nuevo hermano
        /// </summary>
        Task<int> CreateAsync(Hermano entity);
        /// <summary>
        /// Actualiza los datos de un hermano
        /// </summary>
        Task UpdateAsync(Hermano entity);
        /// <summary>
        /// Elimina lógicamente un hermano
        /// </summary>
        Task DeleteAsync(int id);
    }
}