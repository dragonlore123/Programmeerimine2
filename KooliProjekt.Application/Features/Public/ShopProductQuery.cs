using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ShopProductQuery : IRequest<OperationResult<ProductDto>>
    {
        public int Id { get; set; }
    }
}
