using Hermandad.BackEnd.Core.Domain.Models;

namespace Hermandad.BackEnd.Core.Domain.Services
{
    /// <summary>
    /// Interfaz del servicio de recibos
    /// </summary>
    public interface IReciboService
    {
        /// <summary>
        /// Obtiene recibos paginados con búsqueda opcional
        /// </summary>
        Task<PagedResult<ReciboModel>> GetPagedAsync(PagedQuery query);
        /// <summary>
        /// Obtiene recibos paginados de un hermano concreto
        /// </summary>
        Task<PagedResult<ReciboModel>> GetPagedByHermanoIdAsync(int hermanoId, PagedQuery query);
        /// <summary>
        /// Obtiene un recibo por su identificador
        /// </summary>
        Task<ReciboModel> GetByIdAsync(int id);
        /// <summary>
        /// Crea un nuevo recibo
        /// </summary>
        Task<ReciboModel> CreateAsync(ReciboModel model);
        /// <summary>
        /// Actualiza un recibo existente
        /// </summary>
        Task UpdateAsync(ReciboModel model);
        /// <summary>
        /// Elimina lógicamente un recibo
        /// </summary>
        Task DeleteAsync(int id);
    }
}