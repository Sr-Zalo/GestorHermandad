using AutoMapper;
using Hermandad.BackEnd.Core.Application.Commands.Hermano;
using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Repositories;
using HermanoEntity = Hermandad.BackEnd.Core.Domain.Entities.Hermano;
using MediatR;

namespace Hermandad.BackEnd.Core.Application.Handlers.Hermano
{
    /// <summary>
    /// Handler para crear un nuevo hermano
    /// </summary>
    public class AddHermanoHandler : IRequestHandler<AddHermanoCommand, int>
    {
        private readonly IHermanoRepository _hermanoRepo;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor del handler
        /// </summary>
        /// <param name="hermanoRepo">Repositorio de hermanos</param>
        /// <param name="mapper">Instancia del mapper</param>
        public AddHermanoHandler(IHermanoRepository hermanoRepo, IMapper mapper)
        {
            _hermanoRepo = hermanoRepo;
            _mapper = mapper;
        }
        /// <summary>
        /// Maneja la creación de un nuevo hermano
        /// </summary>
        /// <param name="request">Command con los datos del hermano</param>
        /// <param name="ct">Token de cancelación</param>
        public async Task<int> Handle(AddHermanoCommand request, CancellationToken ct)
        {
            var model = request.Model;

            // 1️⃣ VALIDACIONES
            if (string.IsNullOrWhiteSpace(model.Nombre))
                throw new Exception("El nombre del hermano es obligatorio");
            if (string.IsNullOrWhiteSpace(model.IBAN))
                throw new Exception("El IBAN es obligatorio");
            if (model.IBAN.Length > 34)
                throw new Exception("El IBAN no puede superar los 34 caracteres");
            if (model.DNI != null && model.DNI.Length != 9)
                throw new Exception("El DNI debe tener 9 caracteres");

            // 2️⃣ CREAR HERMANO
            var entity = _mapper.Map<HermanoEntity>(model);
            entity.Enabled = true;
            entity.IDate = DateTime.Now;

            return await _hermanoRepo.CreateAsync(entity);
        }
    }
}