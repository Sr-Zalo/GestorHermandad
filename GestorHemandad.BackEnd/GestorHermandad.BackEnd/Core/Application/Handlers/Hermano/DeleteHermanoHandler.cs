using Hermandad.BackEnd.Core.Application.Commands.Hermano;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Hermano
{
    /// <summary>
    /// Handler para eliminar lógicamente un hermano
    /// </summary>
    public class DeleteHermanoHandler : IRequestHandler<DeleteHermanoCommand>
    {
        private readonly IHermanoRepository _hermanoRepo;
        private readonly IReciboRepository _reciboRepo;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="hermanoRepo">Repositorio de hermanos</param>
        /// <param name="reciboRepo">Repositorio de recibos</param>
        public DeleteHermanoHandler(IHermanoRepository hermanoRepo, IReciboRepository reciboRepo)
        {
            _hermanoRepo = hermanoRepo;
            _reciboRepo = reciboRepo;
        }
        /// <summary>
        /// Maneja la eliminación lógica de un hermano
        /// </summary>
        /// <param name="request">Command con el identificador del hermano</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<Unit> Handle(DeleteHermanoCommand request, CancellationToken ct)
        {
            // 1️⃣ VALIDACIONES
            var hermano = await _hermanoRepo.GetByIdAsync(request.Id);
            if (hermano == null)
                throw new Exception("Hermano no encontrado");

            // 2️⃣ VERIFICAR RECIBOS PENDIENTES
            var recibos = await _reciboRepo.GetByHermanoIdAsync(request.Id);
            if (recibos.Any(r => r.Estado == 0))
                throw new Exception("No se puede eliminar un hermano con recibos pendientes");

            // 3️⃣ BORRADO LÓGICO
            await _hermanoRepo.DeleteAsync(request.Id);
            return Unit.Value;
        }

        Task IRequestHandler<DeleteHermanoCommand>.Handle(DeleteHermanoCommand request, CancellationToken cancellationToken)
            => Handle(request, cancellationToken);
    }
}