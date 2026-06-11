using Taz.CA_SOLID_SDD.Domain.Entities;

namespace Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
    }
}
