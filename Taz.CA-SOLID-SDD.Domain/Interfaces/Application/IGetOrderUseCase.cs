using Taz.CA_SOLID_SDD.Domain.Models;

namespace Taz.CA_SOLID_SDD.Domain.Interfaces.Application
{
    public interface IGetOrderUseCase
    {
        Task<OrderModel> ExecuteAsync(Guid id);
    }
}
