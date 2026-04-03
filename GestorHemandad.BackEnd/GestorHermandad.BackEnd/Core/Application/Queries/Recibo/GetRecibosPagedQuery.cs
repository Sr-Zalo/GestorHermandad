using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Queries.Recibo
{
    /// <summary>
    /// Query para obtener recibos paginados
    /// </summary>
    public class GetRecibosPagedQuery : IRequest<PagedResult<ReciboModel>>
    {
        public PagedQuery Query { get; }
        public GetRecibosPagedQuery(PagedQuery query) => Query = query;
    }
}