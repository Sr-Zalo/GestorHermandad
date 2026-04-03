using Hermandad.BackEnd.Core.Domain.Models;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Commands.Recibo
{
    /// <summary>
    /// Command para crear un nuevo recibo
    /// </summary>
    public class AddReciboCommand : IRequest<int>
    {
        /// <summary>
        /// Modelo con los datos del recibo a crear
        /// </summary>
        public ReciboModel Model { get; }
        /// <summary>
        /// Constructor del command
        /// </summary>
        /// <param name="model">Modelo con los datos del recibo</param>
        public AddReciboCommand(ReciboModel model) => Model = model;
    }
}