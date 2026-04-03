using Hermandad.BackEnd.Core.Application.Commands.Recibo;
using Hermandad.BackEnd.Core.Application.Queries.Recibo;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Services;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Services
{
    public class ReciboService : IReciboService
    {
        private readonly IMediator _mediator;

        public ReciboService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task<PagedResult<ReciboModel>> GetPagedAsync(PagedQuery query)
            => _mediator.Send(new GetRecibosPagedQuery(query));

        public Task<PagedResult<ReciboModel>> GetPagedByHermanoIdAsync(int hermanoId, PagedQuery query)
            => _mediator.Send(new GetRecibosByHermanoIdPagedQuery(hermanoId, query));

        public Task<ReciboModel> GetByIdAsync(int id)
            => _mediator.Send(new GetReciboByIdQuery(id));

        public async Task<ReciboModel> CreateAsync(ReciboModel model)
        {
            var id = await _mediator.Send(new AddReciboCommand(model));
            return await GetByIdAsync(id);
        }

        public Task UpdateAsync(ReciboModel model)
            => _mediator.Send(new UpdateReciboCommand(model));

        public Task DeleteAsync(int id)
            => _mediator.Send(new DeleteReciboCommand(id));
    }
}