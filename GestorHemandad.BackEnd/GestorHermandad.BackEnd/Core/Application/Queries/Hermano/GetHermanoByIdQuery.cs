using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Queries.Hermano
{
    /// <summary>
    /// Query para obtener un hermano por su identificador
    /// </summary>
    public class GetHermanoByIdQuery : IRequest<HermanoModel>
    {
        /// <summary>
        /// Identificador del hermano
        /// </summary>
        public int Id { get; }
        /// <summary>
        /// Constructor de la query
        /// </summary>
        /// <param name="id">Identificador del hermano</param>
        public GetHermanoByIdQuery(int id) => Id = id;
    }
}