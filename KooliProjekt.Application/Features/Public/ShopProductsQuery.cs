using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ShopProductsQuery : IRequest<OperationResult<PagedResult<ProductListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int? CategoryId { get; set; }
        public string Search { get; set; }

        // Hinnavahemik
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
