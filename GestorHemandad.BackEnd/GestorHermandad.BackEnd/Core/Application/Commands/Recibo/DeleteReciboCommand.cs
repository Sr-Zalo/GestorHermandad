using MediatR;

namespace Hermandad.BackEnd.Core.Application.Commands.Recibo
{
    /// <summary>
    /// Command para eliminar lógicamente un recibo
    /// </summary>
    public class DeleteReciboCommand : IRequest
    {
        /// <summary>
        /// Identificador del recibo a eliminar
        /// </summary>
        public int Id { get; }
        /// <summary>
        /// Constructor del command
        /// </summary>
        /// <param name="id">Identificador del recibo</param>
        public DeleteReciboCommand(int id) => Id = id;
    }
}