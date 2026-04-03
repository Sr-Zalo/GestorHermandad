using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Commands.Hermano
{
    /// <summary>
    /// Command para actualizar los datos de un hermano
    /// </summary>
    public class UpdateHermanoCommand : IRequest
    {
        /// <summary>
        /// Modelo con los datos actualizados del hermano
        /// </summary>
        public HermanoModel Model { get; }
        /// <summary>
        /// Constructor del command
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados</param>
        public UpdateHermanoCommand(HermanoModel model) => Model = model;
    }
}