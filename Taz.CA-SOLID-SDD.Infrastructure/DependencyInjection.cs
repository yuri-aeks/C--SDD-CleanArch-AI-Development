using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Data;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure;
using Taz.CA_SOLID_SDD.Infrastructure.Repositories;

namespace Taz.CA_SOLID_SDD.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Garante que o Dapper terá uma conexão PostGres injetável
            services.AddScoped<IDbConnection>(sp =>
                new NpgsqlConnection(configuration.GetConnectionString("DefaultConnection")));

            // Aqui você registrará seus repositórios no futuro
            // services.AddScoped<IPedidoRepository, PedidoRepository>();

            services.AddScoped<IOrderRepository, OrderRepository>();

            return services;
        }
    }
}
