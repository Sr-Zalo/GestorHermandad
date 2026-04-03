using AutoMapper;
using Hermandad.BackEnd.Core.Application.Queries.Recibo;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Recibo
{
    /// <summary>
    /// Handler para obtener recibos paginados de un hermano
    /// </summary>
    public class GetRecibosByHermanoIdPagedHandler : IRequestHandler<GetRecibosByHermanoIdPagedQuery, PagedResult<ReciboModel>>
    {
        private readonly IReciboRepository _repo;
        private readonly IMapper _mapper;

        public GetRecibosByHermanoIdPagedHandler(IReciboRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResult<ReciboModel>> Handle(GetRecibosByHermanoIdPagedQuery request, CancellationToken ct)
        {
            var result = await _repo.GetPagedByHermanoIdAsync(request.HermanoId, request.Query);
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