using AutoMapper;
using Hermandad.BackEnd.Core.Application.Queries.Hermano;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Hermano
{
    /// <summary>
    /// Handler para obtener hermanos paginados
    /// </summary>
    public class GetHermanosPagedHandler : IRequestHandler<GetHermanosPagedQuery, PagedResult<HermanoModel>>
    {
        private readonly IHermanoRepository _repo;
        private readonly IMapper _mapper;

        public GetHermanosPagedHandler(IHermanoRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResult<HermanoModel>> Handle(GetHermanosPagedQuery request, CancellationToken ct)
        {
            var result = await _repo.GetPagedAsync(request.Query);
            return new PagedResult<HermanoModel>
            {
                Data = _mapper.Map<IEnumerable<HermanoModel>>(result.Data),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }
    }
}