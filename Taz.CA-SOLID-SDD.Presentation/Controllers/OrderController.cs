using Microsoft.AspNetCore.Mvc;
using Taz.CA_SOLID_SDD.Domain.Interfaces.Application;
using Taz.CA_SOLID_SDD.Domain.Models;
using Taz.CA_SOLID_SDD.Domain.Models.Controllers.Response;

namespace Taz.CA_SOLID_SDD.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/orders")]
    public class OrderController : ControllerBase
    {
        private readonly IGetOrderUseCase _getOrderUseCase;

        public OrderController(IGetOrderUseCase getOrderUseCase)
        {
            _getOrderUseCase = getOrderUseCase ?? throw new ArgumentNullException(nameof(getOrderUseCase));
        }

        /// <summary>
        /// Retrieves the details of a specific order by id.
        /// </summary>
        /// <param name="id">The unique identifier of the order.</param>
        /// <returns>A BaseResponse containing the OrderModel when found.</returns>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(BaseResponse<OrderModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id)
        {
            var order = await _getOrderUseCase.ExecuteAsync(id);
            var response = new BaseResponse<OrderModel> { Data = order };
            return Ok(response);
        }
    }
}
