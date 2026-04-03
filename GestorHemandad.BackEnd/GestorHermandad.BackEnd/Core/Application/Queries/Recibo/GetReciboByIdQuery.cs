using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Queries.Recibo
{
    /// <summary>
    /// Query para obtener un recibo por su identificador
    /// </summary>
    public class GetReciboByIdQuery : IRequest<ReciboModel>
    {
        /// <summary>
        /// Identificador del recibo
        /// </summary>
        public int Id { get; }
        /// <summary>
        /// Constructor de la query
        /// </summary>
        /// <param name="id">Identificador del recibo</param>
        public GetReciboByIdQuery(int id) => Id = id;
    }
}