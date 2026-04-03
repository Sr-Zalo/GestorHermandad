using AutoMapper;
using Hermandad.BackEnd.Core.Application.Commands.Recibo;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Recibo
{
    /// <summary>
    /// Handler para actualizar un recibo existente
    /// </summary>
    public class UpdateReciboHandler : IRequestHandler<UpdateReciboCommand>
    {
        private readonly IReciboRepository _reciboRepo;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="reciboRepo">Repositorio de recibos</param>
        /// <param name="mapper">Instancia del mapper</param>
        public UpdateReciboHandler(IReciboRepository reciboRepo, IMapper mapper)
        {
            _reciboRepo = reciboRepo;
            _mapper = mapper;
        }
        /// <summary>
        /// Maneja la actualización de un recibo
        /// </summary>
        /// <param name="request">Command con los datos actualizados</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<Unit> Handle(UpdateReciboCommand request, CancellationToken ct)
        {
            var model = request.Model;

            // 1️⃣ VALIDACIONES
            var current = await _reciboRepo.GetByIdAsync(model.ReciboId);
            if (current == null)
                throw new Exception("Recibo no encontrado");
            if (model.Importe <= 0)
                throw new Exception("El importe debe ser mayor que cero");
            if (model.Estado < 0 || model.Estado > 2)
                throw new Exception("Estado no válido. 0=Pendiente, 1=Pagado, 2=Devuelto");

            // 2️⃣ ACTUALIZAR CAMPOS
            current.Concepto = model.Concepto;
            current.Importe = model.Importe;
            current.Estado = model.Estado;
            current.FechaPago = model.Estado == 1 ? model.FechaPago ?? DateTime.Now : null;
            current.UDate = DateTime.Now;

            await _reciboRepo.UpdateAsync(current);
            return Unit.Value;
        }

        Task IRequestHandler<UpdateReciboCommand>.Handle(UpdateReciboCommand request, CancellationToken cancellationToken)
            => Handle(request, cancellationToken);
    }
}