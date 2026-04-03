using MediatR;

namespace Hermandad.BackEnd.Core.Application.Commands.Hermano
{
    /// <summary>
    /// Command para eliminar lógicamente un hermano
    /// </summary>
    public class DeleteHermanoCommand : IRequest
    {
        /// <summary>
        /// Identificador del hermano a eliminar
        /// </summary>
        public int Id { get; }
        /// <summary>
        /// Constructor del command
        /// </summary>
        /// <param name="id">Identificador del hermano</param>
        public DeleteHermanoCommand(int id) => Id = id;
    }
}