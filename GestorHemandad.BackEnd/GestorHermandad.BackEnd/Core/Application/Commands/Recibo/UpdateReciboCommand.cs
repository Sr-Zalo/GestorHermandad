using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Commands.Recibo
{
    /// <summary>
    /// Command para actualizar un recibo existente
    /// </summary>
    public class UpdateReciboCommand : IRequest
    {
        /// <summary>
        /// Modelo con los datos actualizados del recibo
        /// </summary>
        public ReciboModel Model { get; }
        /// <summary>
        /// Constructor del command
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados</param>
        public UpdateReciboCommand(ReciboModel model) => Model = model;
    }
}