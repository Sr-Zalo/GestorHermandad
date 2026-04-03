using AutoMapper;
using Hermandad.BackEnd.Core.Domain.Entities;

namespace Hermandad.BackEnd.Infrastructure.Mappers
{
    /// <summary>
    /// Mapper de entidad Hermano
    /// </summary>
    public class HermanoMapper : Profile
    {
        /// <summary>
        /// Configuración del mapper de Hermano
        /// </summary>
        public HermanoMapper()
        {
            CreateMap<Hermano, Hermano>().ReverseMap();
        }
    }

    /// <summary>
    /// Mapper de entidad Recibo
    /// </summary>
    public class ReciboMapper : Profile
    {
        /// <summary>
        /// Configuración del mapper de Recibo
        /// </summary>
        public ReciboMapper()
        {
            CreateMap<Recibo, Recibo>().ReverseMap();
        }
    }
}