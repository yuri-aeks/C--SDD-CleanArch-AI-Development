using FluentAssertions;
using Moq;
using Taz.CA_SOLID_SDD.Application.UseCases;
using Taz.CA_SOLID_SDD.Domain.Entities;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Infrastructure;
using Taz.CA_SOLID_SDD.Domain.Exceptions;
using Taz.CA_SOLID_SDD.Domain.Models;

namespace Taz.CA_SOLID_SDD.Application.Tests
{
    public class GetOrderUseCaseTests
    {
        [Fact]
        public async Task ExecuteAsync_WhenOrderDoesNotExist_ShouldThrowNotFoundException()
        {
            // Arrange
            var repositoryMock = new Mock<IOrderRepository>();
            var id = Guid.NewGuid();
            repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Order?)null);
            var useCase = new GetOrderUseCase(repositoryMock.Object);

            // Act
            Func<Task> action = async () => await useCase.ExecuteAsync(id);

            // Assert
            await action.Should().ThrowAsync<NotFoundException>().WithMessage("Order not found.");
            repositoryMock.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WhenOrderExists_ShouldReturnMappedOrderModel()
        {
            // Arrange
            var repositoryMock = new Mock<IOrderRepository>();
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                OrderDate = DateTime.UtcNow,
                Status = "Created"
            };

            repositoryMock.Setup(r => r.GetByIdAsync(order.Id)).ReturnsAsync(order);
            var useCase = new GetOrderUseCase(repositoryMock.Object);

            // Act
            var result = await useCase.ExecuteAsync(order.Id);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<OrderModel>();
            result.Id.Should().Be(order.Id);
            result.UserId.Should().Be(order.UserId);
            result.OrderDate.Should().Be(order.OrderDate);
            result.Status.Should().Be(order.Status);
            repositoryMock.Verify(r => r.GetByIdAsync(order.Id), Times.Once);
        }
    }
}
