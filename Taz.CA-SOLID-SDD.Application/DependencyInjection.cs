using Microsoft.Extensions.DependencyInjection;
using Taz.CA_SOLID_SDD.Application.UseCases;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Application;

namespace Taz.CA_SOLID_SDD.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IGetOrderUseCase, GetOrderUseCase>();
            return services;
        }
    }
}
