using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Ostukorvi vormistamine tellimuseks ja (simuleeritud) maksmine
    public class CheckoutCommand : IRequest<OperationResult<OrderDto>>, ITransactional
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string ShippingAddress { get; set; }
    }
}
