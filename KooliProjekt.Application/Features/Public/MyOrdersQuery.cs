using System;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOrdersQuery : IRequest<OperationResult<PagedResult<OrderListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Kindel väärtus
        public OrderStatus? Status { get; set; }

        // Kuupäevade vahemik (kaasa arvatud)
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
