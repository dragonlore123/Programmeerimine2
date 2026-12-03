using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class AddToCartCommand : IRequest<OperationResult<OrderDto>>, ITransactional
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
