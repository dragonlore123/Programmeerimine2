using System;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQuery : IRequest<OperationResult<PagedResult<OrderListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Kindlad väärtused
        public OrderStatus? Status { get; set; }
        public int? UserId { get; set; }

        // Kliendi nime või e-posti osa järgi otsimine
        public string Customer { get; set; }

        // Kuupäevade vahemik (kaasa arvatud)
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        // Tellimuse summa vahemik
        public decimal? MinTotal { get; set; }
        public decimal? MaxTotal { get; set; }

        // Erijuhud: tellimus ilma ridadeta ja tellimus ilma kasutajata (admini loodud)
        public bool? IsEmpty { get; set; }
        public bool? HasUser { get; set; }
    }
}
