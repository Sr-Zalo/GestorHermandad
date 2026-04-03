using Hermandad.BackEnd.Core.Domain.Services;
using Hermandad.BackEnd.Core.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hermandad.BackEnd.Business.Registration
{
    /// <summary>
    /// Registro de dependencias de la capa de negocio
    /// </summary>
    public static class BusinessRegistration
    {
        /// <summary>
        /// Registra los servicios de negocio en el contenedor de dependencias
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        public static IServiceCollection AddBusiness(this IServiceCollection services)
        {
            services.AddScoped<IHermanoService, HermanoService>();
            services.AddScoped<IReciboService, ReciboService>();
            return services;
        }
    }
}