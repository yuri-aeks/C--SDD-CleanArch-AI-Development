using Dapper;
using System.Data;
using Taz.CA_SOLID_SDD.Domain.Entities;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure;

namespace Taz.CA_SOLID_SDD.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnection _dbConnection;

        public ProductRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            const string sql = @"
            SELECT 
                id AS Id, 
                categoriaid AS CategoryId, 
                nome AS Name, 
                preco AS Price, 
                estoque AS Amount 
            FROM produto 
            WHERE id = @Id";

            return await _dbConnection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
        }
    }
}
