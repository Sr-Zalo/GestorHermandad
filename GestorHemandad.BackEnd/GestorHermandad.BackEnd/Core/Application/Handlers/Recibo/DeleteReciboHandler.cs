using Hermandad.BackEnd.Core.Application.Commands.Recibo;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Recibo
{
    /// <summary>
    /// Handler para eliminar lógicamente un recibo
    /// </summary>
    public class DeleteReciboHandler : IRequestHandler<DeleteReciboCommand>
    {
        private readonly IReciboRepository _reciboRepo;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="reciboRepo">Repositorio de recibos</param>
        public DeleteReciboHandler(IReciboRepository reciboRepo)
        {
            _reciboRepo = reciboRepo;
        }
        /// <summary>
        /// Maneja la eliminación lógica de un recibo
        /// </summary>
        /// <param name="request">Command con el identificador del recibo</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<Unit> Handle(DeleteReciboCommand request, CancellationToken ct)
        {
            var recibo = await _reciboRepo.GetByIdAsync(request.Id);
            if (recibo == null)
                throw new Exception("Recibo no encontrado");
            if (recibo.Estado == 1)
                throw new Exception("No se puede eliminar un recibo ya pagado");

            await _reciboRepo.DeleteAsync(request.Id);
            return Unit.Value;
        }

        Task IRequestHandler<DeleteReciboCommand>.Handle(DeleteReciboCommand request, CancellationToken cancellationToken)
            => Handle(request, cancellationToken);
    }
}