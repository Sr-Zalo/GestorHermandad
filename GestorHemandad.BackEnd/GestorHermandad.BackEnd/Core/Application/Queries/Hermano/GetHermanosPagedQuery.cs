using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Queries.Hermano
{
    /// <summary>
    /// Query para obtener hermanos paginados
    /// </summary>
    public class GetHermanosPagedQuery : IRequest<PagedResult<HermanoModel>>
    {
        public PagedQuery Query { get; }
        public GetHermanosPagedQuery(PagedQuery query) => Query = query;
    }
}