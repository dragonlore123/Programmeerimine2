using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOrderQuery : IRequest<OperationResult<OrderDto>>
    {
        public int Id { get; set; }
    }
}
