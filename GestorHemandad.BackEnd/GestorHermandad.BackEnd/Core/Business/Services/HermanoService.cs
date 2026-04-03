using Hermandad.BackEnd.Core.Application.Commands.Hermano;
using Hermandad.BackEnd.Core.Application.Queries.Hermano;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Services;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Services
{
    public class HermanoService : IHermanoService
    {
        private readonly IMediator _mediator;

        public HermanoService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task<PagedResult<HermanoModel>> GetPagedAsync(PagedQuery query)
            => _mediator.Send(new GetHermanosPagedQuery(query));

        public Task<HermanoModel> GetByIdAsync(int id)
            => _mediator.Send(new GetHermanoByIdQuery(id));

        public async Task<HermanoModel> CreateAsync(HermanoModel model)
        {
            var id = await _mediator.Send(new AddHermanoCommand(model));
            return await GetByIdAsync(id);
        }

        public Task UpdateAsync(HermanoModel model)
            => _mediator.Send(new UpdateHermanoCommand(model));

        public Task DeleteAsync(int id)
            => _mediator.Send(new DeleteHermanoCommand(id));
    }
}