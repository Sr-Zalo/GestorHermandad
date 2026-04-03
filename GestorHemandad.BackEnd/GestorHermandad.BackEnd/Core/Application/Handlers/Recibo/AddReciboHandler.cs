using AutoMapper;
using Hermandad.BackEnd.Core.Application.Commands.Recibo;
using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;
using ReciboEntity = Hermandad.BackEnd.Core.Domain.Entities.Recibo;

namespace Hermandad.BackEnd.Core.Application.Handlers.Recibo
{
    /// <summary>
    /// Handler para crear un nuevo recibo
    /// </summary>
    public class AddReciboHandler : IRequestHandler<AddReciboCommand, int>
    {
        private readonly IReciboRepository _reciboRepo;
        private readonly IHermanoRepository _hermanoRepo;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="reciboRepo">Repositorio de recibos</param>
        /// <param name="hermanoRepo">Repositorio de hermanos</param>
        /// <param name="mapper">Instancia del mapper</param>
        public AddReciboHandler(IReciboRepository reciboRepo, IHermanoRepository hermanoRepo, IMapper mapper)
        {
            _reciboRepo = reciboRepo;
            _hermanoRepo = hermanoRepo;
            _mapper = mapper;
        }
        /// <summary>
        /// Maneja la creación de un nuevo recibo
        /// </summary>
        /// <param name="request">Command con los datos del recibo</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<int> Handle(AddReciboCommand request, CancellationToken ct)
        {
            var model = request.Model;

            // 1️⃣ VALIDACIONES
            var hermano = await _hermanoRepo.GetByIdAsync(model.HermanoId);
            if (hermano == null)
                throw new Exception("Hermano no encontrado");
            if (!hermano.Enabled)
                throw new Exception("No se puede crear un recibo para un hermano dado de baja");
            if (model.Importe <= 0)
                throw new Exception("El importe debe ser mayor que cero");

            // 2️⃣ CREAR RECIBO
            var entity = _mapper.Map<ReciboEntity>(model);
            entity.Enabled = true;
            entity.Estado = 0; // Pendiente
            entity.FechaEmision = DateTime.Now;
            entity.IDate = DateTime.Now;

            return await _reciboRepo.CreateAsync(entity);
        }
    }
}