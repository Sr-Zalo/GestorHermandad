namespace Hermandad.BackEnd.Core.Domain.Models
{
    /// <summary>
    /// Modelo genérico para respuestas paginadas
    /// </summary>
    public class PagedResult<T>
    {
        /// <summary>
        /// Datos de la página actual
        /// </summary>
        public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
        /// <summary>
        /// Página actual
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// Tamaño de página
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// Total de registros
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// Total de páginas
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}