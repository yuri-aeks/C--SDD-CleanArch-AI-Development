using System.Data;
using Dapper;
using Taz.CA_SOLID_SDD.Domain.Entities;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure;

namespace Taz.CA_SOLID_SDD.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDbConnection _dbConnection;

        public OrderRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            const string sql = @"
            SELECT 
                id AS Id, 
                usuarioid AS UserId, 
                datapedido AS OrderDate, 
                status AS Status 
            FROM pedido 
            WHERE id = @Id";

            return await _dbConnection.QueryFirstOrDefaultAsync<Order>(sql, new { Id = id });
        }
    }
}
