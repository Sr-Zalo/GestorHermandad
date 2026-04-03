using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Queries.Recibo
{
    /// <summary>
    /// Query para obtener recibos paginados de un hermano
    /// </summary>
    public class GetRecibosByHermanoIdPagedQuery : IRequest<PagedResult<ReciboModel>>
    {
        public int HermanoId { get; }
        public PagedQuery Query { get; }
        public GetRecibosByHermanoIdPagedQuery(int hermanoId, PagedQuery query)
        {
            HermanoId = hermanoId;
            Query = query;
        }
    }
}