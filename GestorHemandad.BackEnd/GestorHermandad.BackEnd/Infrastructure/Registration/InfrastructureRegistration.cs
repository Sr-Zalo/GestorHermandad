using Hermandad.BackEnd.Core.Domain.Repositories;
using Hermandad.BackEnd.Infrastructure.Mappers;
using Hermandad.BackEnd.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Hermandad.BackEnd.Infrastructure.Registration
{
    /// <summary>
    /// Registro de dependencias de la capa de infraestructura
    /// </summary>
    public static class InfrastructureRegistration
    {
        /// <summary>
        /// Registra los servicios de infraestructura en el contenedor de dependencias
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IHermanoRepository, HermanoRepository>();
            services.AddScoped<IReciboRepository, ReciboRepository>();
            services.AddAutoMapper(typeof(HermanoProfile), typeof(ReciboProfile));
            return services;
        }
    }
}