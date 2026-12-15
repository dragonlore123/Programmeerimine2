using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Products
{
    public class ListProductsQuery : IRequest<OperationResult<PagedResult<ProductListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Kindel väärtus
        public int? CategoryId { get; set; }

        // Nime osa järgi otsimine
        public string Name { get; set; }

        // Hinnavahemik
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Erijuht: true - toodet on tellitud, false - toodet pole kunagi tellitud
        public bool? IsOrdered { get; set; }
    }
}
