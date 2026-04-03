using AutoMapper;
using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Models;

namespace Hermandad.BackEnd.Infrastructure.Mappers
{
    /// <summary>
    /// Profile de mapeo entre HermanoModel y Hermano
    /// </summary>
    public class HermanoProfile : Profile
    {
        /// <summary>
        /// Configuración del profile de Hermano
        /// </summary>
        public HermanoProfile()
        {
            CreateMap<HermanoModel, Hermano>()
                .ForMember(dest => dest.HermanoId, opt => opt.MapFrom(src => src.HermanoId))
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
                .ForMember(dest => dest.Apellidos, opt => opt.MapFrom(src => src.Apellidos))
                .ForMember(dest => dest.Direccion, opt => opt.MapFrom(src => src.Direccion))
                .ForMember(dest => dest.IBAN, opt => opt.MapFrom(src => src.IBAN))
                .ForMember(dest => dest.DNI, opt => opt.MapFrom(src => src.DNI))
                .ReverseMap();
        }
    }

    /// <summary>
    /// Profile de mapeo entre ReciboModel y Recibo
    /// </summary>
    public class ReciboProfile : Profile
    {
        /// <summary>
        /// Configuración del profile de Recibo
        /// </summary>
        public ReciboProfile()
        {
            CreateMap<ReciboModel, Recibo>()
                .ForMember(dest => dest.ReciboId, opt => opt.MapFrom(src => src.ReciboId))
                .ForMember(dest => dest.HermanoId, opt => opt.MapFrom(src => src.HermanoId))
                .ForMember(dest => dest.Concepto, opt => opt.MapFrom(src => src.Concepto))
                .ForMember(dest => dest.Importe, opt => opt.MapFrom(src => src.Importe))
                .ForMember(dest => dest.FechaEmision, opt => opt.MapFrom(src => src.FechaEmision))
                .ForMember(dest => dest.FechaPago, opt => opt.MapFrom(src => src.FechaPago))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado))
                .ForMember(dest => dest.Hermano, opt => opt.Ignore()) // Propiedad de navegación, se ignora en el mapeo
                .ReverseMap()
                .ForMember(dest => dest.NombreHermano, opt => opt.MapFrom(src => src.Hermano != null
                    ? $"{src.Hermano.Nombre} {src.Hermano.Apellidos}"
                    : string.Empty));
        }
    }
}