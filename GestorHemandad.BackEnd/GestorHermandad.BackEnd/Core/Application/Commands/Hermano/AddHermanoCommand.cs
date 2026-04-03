using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Commands.Hermano
{
    /// <summary>
    /// Command para crear un nuevo hermano
    /// </summary>
    public class AddHermanoCommand : IRequest<int>
    {
        /// <summary>
        /// Modelo con los datos del hermano a crear
        /// </summary>
        public HermanoModel Model { get; }
        /// <summary>
        /// Constructor del command
        /// </summary>
        /// <param name="model">Modelo con los datos del hermano</param>
        public AddHermanoCommand(HermanoModel model) => Model = model;
    }
}