using AutoMapper;
using Hermandad.BackEnd.Core.Application.Commands.Hermano;
using Hermandad.BackEnd.Core.Domain.Repositories;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Hermano
{
    /// <summary>
    /// Handler para actualizar los datos de un hermano
    /// </summary>
    public class UpdateHermanoHandler : IRequestHandler<UpdateHermanoCommand>
    {
        private readonly IHermanoRepository _hermanoRepo;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="hermanoRepo">Repositorio de hermanos</param>
        /// <param name="mapper">Instancia del mapper</param>
        public UpdateHermanoHandler(IHermanoRepository hermanoRepo, IMapper mapper)
        {
            _hermanoRepo = hermanoRepo;
            _mapper = mapper;
        }
        /// <summary>
        /// Maneja la actualización de un hermano
        /// </summary>
        /// <param name="request">Command con los datos actualizados</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<Unit> Handle(UpdateHermanoCommand request, CancellationToken ct)
        {
            var model = request.Model;

            // 1️⃣ VALIDACIONES
            var current = await _hermanoRepo.GetByIdAsync(model.HermanoId);
            if (current == null)
                throw new Exception("Hermano no encontrado");
            if (string.IsNullOrWhiteSpace(model.Nombre))
                throw new Exception("El nombre del hermano es obligatorio");
            if (string.IsNullOrWhiteSpace(model.IBAN))
                throw new Exception("El IBAN es obligatorio");
            if (model.IBAN.Length > 34)
                throw new Exception("El IBAN no puede superar los 34 caracteres");
            if (model.DNI != null && model.DNI.Length != 9)
                throw new Exception("El DNI debe tener 9 caracteres");

            // 2️⃣ ACTUALIZAR CAMPOS
            current.Nombre = model.Nombre;
            current.Apellidos = model.Apellidos;
            current.Direccion = model.Direccion;
            current.IBAN = model.IBAN;
            current.DNI = model.DNI;
            current.UDate = DateTime.Now;

            await _hermanoRepo.UpdateAsync(current);
            return Unit.Value;
        }

        Task IRequestHandler<UpdateHermanoCommand>.Handle(UpdateHermanoCommand request, CancellationToken cancellationToken)
            => Handle(request, cancellationToken);
    }
}