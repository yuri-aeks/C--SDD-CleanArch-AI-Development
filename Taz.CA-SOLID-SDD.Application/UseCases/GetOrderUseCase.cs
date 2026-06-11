using Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure;
using Taz.CA_SOLID_SDD.Domain.Exceptions;
using Taz.CA_SOLID_SDD.Domain.Models;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Application;

namespace Taz.CA_SOLID_SDD.Application.UseCases
{
    public class GetOrderUseCase : IGetOrderUseCase
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderUseCase(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        public async Task<OrderModel> ExecuteAsync(Guid id)
        {
            var order = await _orderRepository.GetByIdAsync(id);

            if (order == null)
                throw new NotFoundException("Order not found.");

            return new OrderModel
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                Status = order.Status
            };
        }
    }
}
