using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    // Avaliku API tellimuste ühised päringud. Kõik päringud on piiratud käesoleva kasutajaga.
    internal static class PublicOrders
    {
        // Ostukorv on kasutaja kõige uuem tellimus staatusega New
        public static Task<Order> FindCartAsync(ApplicationDbContext context, int userId, CancellationToken cancellationToken)
        {
            return context.Orders
                .Include(order => order.Items)
                .Where(order => order.UserId == userId && order.Status == OrderStatus.New)
                .OrderByDescending(order => order.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public static async Task<OrderDto> LoadOrderAsync(ApplicationDbContext context, int userId, int orderId, CancellationToken cancellationToken)
        {
            var dto = await context.Orders
                .AsNoTracking()
                .Where(order => order.Id == orderId && order.UserId == userId)
                .Select(order => new OrderDto
                {
                    Id = order.Id,
                    OrderDate = order.OrderDate,
                    CustomerName = order.CustomerName,
                    CustomerEmail = order.CustomerEmail,
                    ShippingAddress = order.ShippingAddress,
                    Status = order.Status,
                    UserId = order.UserId,
                    UserName = order.User.UserName,
                    Total = order.Items.Sum(item => item.Quantity * item.UnitPrice)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (dto == null)
            {
                return null;
            }

            dto.Items = await context.OrderItems
                .AsNoTracking()
                .Where(item => item.OrderId == orderId)
                .OrderBy(item => item.Id)
                .Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    OrderId = item.OrderId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.Quantity * item.UnitPrice
                })
                .ToListAsync(cancellationToken);

            return dto;
        }
    }
}
