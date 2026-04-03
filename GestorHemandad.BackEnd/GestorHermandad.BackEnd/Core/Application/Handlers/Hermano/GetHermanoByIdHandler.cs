using AutoMapper;
using Hermandad.BackEnd.Core.Application.Queries.Hermano;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Hermano
{
    /// <summary>
    /// Handler para obtener un hermano por su identificador
    /// </summary>
    public class GetHermanoByIdHandler : IRequestHandler<GetHermanoByIdQuery, HermanoModel>
    {
        private readonly IHermanoRepository _repo;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="repo">Repositorio de hermanos</param>
        /// <param name="mapper">Instancia del mapper</param>
        public GetHermanoByIdHandler(IHermanoRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        /// <summary>
        /// Maneja la obtención de un hermano por id
        /// </summary>
        /// <param name="request">Query con el identificador del hermano</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<HermanoModel> Handle(GetHermanoByIdQuery request, CancellationToken ct)
        {
            var hermano = await _repo.GetByIdAsync(request.Id);
            if (hermano == null)
                throw new Exception("Hermano no encontrado");
            return _mapper.Map<HermanoModel>(hermano);
        }
    }
}