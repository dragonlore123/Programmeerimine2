using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, OperationResult<PagedResult<OrderListItemDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListOrdersQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<OrderListItemDto>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OrderListItemDto>>();

            if (ReturnsNothing(request))
            {
                result.Value = PagedResult<OrderListItemDto>.Empty(request.Page, request.PageSize);
                return result;
            }

            IQueryable<Order> query = _context.Orders.AsNoTracking();

            if (request.Status.HasValue)
            {
                query = query.Where(order => order.Status == request.Status.Value);
            }

            if (request.UserId.HasValue)
            {
                query = query.Where(order => order.UserId == request.UserId.Value);
            }

            if (request.HasUser.HasValue)
            {
                query = request.HasUser.Value
                    ? query.Where(order => order.UserId != null)
                    : query.Where(order => order.UserId == null);
            }

            if (!string.IsNullOrWhiteSpace(request.Customer))
            {
                var customer = request.Customer.Trim();
                query = query.Where(order => order.CustomerName.Contains(customer) || order.CustomerEmail.Contains(customer));
            }

            if (request.DateFrom.HasValue)
            {
                var from = request.DateFrom.Value.Date;
                query = query.Where(order => order.OrderDate >= from);
            }

            if (request.DateTo.HasValue)
            {
                // Lõppkuupäev kaasa arvatud: kõik, mis on enne järgmise päeva algust
                var to = request.DateTo.Value.Date.AddDays(1);
                query = query.Where(order => order.OrderDate < to);
            }

            if (request.IsEmpty.HasValue)
            {
                query = request.IsEmpty.Value
                    ? query.Where(order => !order.Items.Any())
                    : query.Where(order => order.Items.Any());
            }

            if (request.MinTotal.HasValue)
            {
                query = query.Where(order => order.Items.Sum(item => item.Quantity * item.UnitPrice) >= request.MinTotal.Value);
            }

            if (request.MaxTotal.HasValue)
            {
                query = query.Where(order => order.Items.Sum(item => item.Quantity * item.UnitPrice) <= request.MaxTotal.Value);
            }

            result.Value = await query
                .OrderByDescending(order => order.OrderDate)
                .Select(order => new OrderListItemDto
                {
                    Id = order.Id,
                    OrderDate = order.OrderDate,
                    CustomerName = order.CustomerName,
                    Status = order.Status,
                    ItemCount = order.Items.Count,
                    Total = order.Items.Sum(item => item.Quantity * item.UnitPrice)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }

        private static bool ReturnsNothing(ListOrdersQuery request)
        {
            if (request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom.Value.Date > request.DateTo.Value.Date)
            {
                return true;
            }

            if (request.MinTotal > request.MaxTotal)
            {
                return true;
            }

            // Tühja tellimuse summa on alati 0
            if (request.IsEmpty == true && request.MinTotal > 0)
            {
                return true;
            }

            // Kindla kasutaja tellimused, aga samal ajal ainult kasutajata tellimused
            if (request.UserId.HasValue && request.HasUser == false)
            {
                return true;
            }

            return false;
        }
    }
}
