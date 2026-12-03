using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOrdersQueryHandler : IRequestHandler<MyOrdersQuery, OperationResult<PagedResult<OrderListItemDto>>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public MyOrdersQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<OrderListItemDto>>> Handle(MyOrdersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OrderListItemDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            // Tellimuste ajalugu: ainult oma vormistatud tellimused, ostukorv (New) ei ole ajaloos
            result.Value = await _context.Orders
                .AsNoTracking()
                .Where(order => order.UserId == userId && order.Status != OrderStatus.New)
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
    }
}
