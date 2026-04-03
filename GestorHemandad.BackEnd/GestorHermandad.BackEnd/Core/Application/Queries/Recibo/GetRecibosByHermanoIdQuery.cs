using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Queries.Recibo
{
    /// <summary>
    /// Query para obtener todos los recibos de un hermano concreto
    /// </summary>
    public class GetRecibosByHermanoIdQuery : IRequest<IEnumerable<ReciboModel>>
    {
        /// <summary>
        /// Identificador del hermano
        /// </summary>
        public int HermanoId { get; }
        /// <summary>
        /// Constructor de la query
        /// </summary>
        /// <param name="hermanoId">Identificador del hermano</param>
        public GetRecibosByHermanoIdQuery(int hermanoId) => HermanoId = hermanoId;
    }
}