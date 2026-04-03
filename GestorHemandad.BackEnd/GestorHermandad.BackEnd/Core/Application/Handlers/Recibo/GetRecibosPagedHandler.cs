using AutoMapper;
using Hermandad.BackEnd.Core.Application.Queries.Recibo;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Recibo
{
    /// <summary>
    /// Handler para obtener recibos paginados
    /// </summary>
    public class GetRecibosPagedHandler : IRequestHandler<GetRecibosPagedQuery, PagedResult<ReciboModel>>
    {
        private readonly IReciboRepository _repo;
        private readonly IMapper _mapper;

        public GetRecibosPagedHandler(IReciboRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResult<ReciboModel>> Handle(GetRecibosPagedQuery request, CancellationToken ct)
        {
            var result = await _repo.GetPagedAsync(request.Query);
            return new PagedResult<ReciboModel>
            {
                Data = _mapper.Map<IEnumerable<ReciboModel>>(result.Data),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }
    }
}