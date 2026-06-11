using Dapper;
using System.Data;
using Taz.CA_SOLID_SDD.Domain.Entities;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure;

namespace Taz.CA_SOLID_SDD.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _dbConnection;

        public UserRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            const string sql = @"
            SELECT 
                Id AS Id, 
                Name AS Name, 
                Email AS Email, 
                RegisterDate AS RegisterDate 
            FROM User 
            WHERE Id = @Id";

            return await _dbConnection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }
    }
}
