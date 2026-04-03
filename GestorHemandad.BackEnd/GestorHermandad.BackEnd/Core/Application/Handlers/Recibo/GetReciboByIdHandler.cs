using AutoMapper;
using Hermandad.BackEnd.Core.Application.Queries.Recibo;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Recibo
{
    /// <summary>
    /// Handler para obtener un recibo por su identificador
    /// </summary>
    public class GetReciboByIdHandler : IRequestHandler<GetReciboByIdQuery, ReciboModel>
    {
        private readonly IReciboRepository _repo;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="repo">Repositorio de recibos</param>
        /// <param name="mapper">Instancia del mapper</param>
        public GetReciboByIdHandler(IReciboRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        /// <summary>
        /// Maneja la obtención de un recibo por id
        /// </summary>
        /// <param name="request">Query con el identificador del recibo</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<ReciboModel> Handle(GetReciboByIdQuery request, CancellationToken ct)
        {
            var recibo = await _repo.GetByIdAsync(request.Id);
            if (recibo == null)
                throw new Exception("Recibo no encontrado");
            return _mapper.Map<ReciboModel>(recibo);
        }
    }
}