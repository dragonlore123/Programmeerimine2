using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderItems
{
    public class ListOrderItemsQuery : IRequest<OperationResult<PagedResult<OrderItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Kindlad väärtused
        public int? OrderId { get; set; }
        public int? ProductId { get; set; }

        // Toote nime osa järgi otsimine
        public string ProductName { get; set; }

        // Koguse ja ühikuhinna vahemik
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
        public decimal? MinUnitPrice { get; set; }
        public decimal? MaxUnitPrice { get; set; }
    }
}
