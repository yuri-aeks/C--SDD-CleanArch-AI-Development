using FluentValidation;
using Taz.CA_SOLID_SDD.Domain.Models.Controllers.Request;

namespace Taz.CA_SOLID_SDD.Presentation.Validators
{
     public class GetOrderRequestValidator : AbstractValidator<GetOrderRequest>
    {
        public GetOrderRequestValidator()
        {
            RuleFor(x => x.PedidoId)
                .NotEmpty().WithMessage("PedidoId must not be empty")
                .Must(id => id != Guid.Empty).WithMessage("PedidoId must not be Guid.Empty");
        }
    }
}
