using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Application;
using Taz.CA_SOLID_SDD.Domain.Models;
using Taz.CA_SOLID_SDD.Domain.Models.Controllers.Response;
using Taz.CA_SOLID_SDD.Presentation.Controllers;

namespace Taz.CA_SOLID_SDD.Presentation.Tests
{
    public class OrderControllerTests
    {
        [Fact]
        public async Task GetByIdAsync_WhenOrderExists_ReturnsOkWithBaseResponse()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new OrderModel { Id = orderId, UserId = Guid.NewGuid(), OrderDate = DateTime.UtcNow, Status = "Created" };
            var useCaseMock = new Mock<IGetOrderUseCase>();
            useCaseMock.Setup(u => u.ExecuteAsync(orderId)).ReturnsAsync(order);

            var controller = new OrderController(useCaseMock.Object);

            // Act
            var actionResult = await controller.GetByIdAsync(orderId);

            // Assert
            actionResult.Should().BeOfType<OkObjectResult>();
            var okResult = actionResult as OkObjectResult;
            okResult?.Value.Should().BeOfType<BaseResponse<OrderModel>>();
            var response = okResult?.Value as BaseResponse<OrderModel>;
            response?.Data.Should().NotBeNull();
            response?.Data?.Id.Should().Be(orderId);
            useCaseMock.Verify(u => u.ExecuteAsync(orderId), Times.Once);
        }


        // fix on next commit
        //[Fact]
        //public async Task GetByIdAsync_WhenUseCaseThrowsNotFound_ReturnsNotFound()
        //{
        //    // Arrange
        //    var orderId = Guid.NewGuid();
        //    var useCaseMock = new Mock<IGetOrderUseCase>();
        //    useCaseMock.Setup(u => u.ExecuteAsync(orderId)).ThrowsAsync(new Taz.CA_SOLID_SDD.Domain.Exceptions.NotFoundException("Order not found."));

        //    var controller = new OrderController(useCaseMock.Object);

        //    // Act
        //    var actionResult = await controller.GetByIdAsync(orderId);

        //    // Assert
        //    // The controller currently relies on global exception handler; in unit test we assert that calling the action throws the NotFoundException
        //    await FluentActions.Invoking(async () => await controller.GetByIdAsync(orderId)).Should().ThrowAsync<Taz.CA_SOLID_SDD.Domain.Exceptions.NotFoundException>();
        //    useCaseMock.Verify(u => u.ExecuteAsync(orderId), Times.Once);
        //}
    }
}
