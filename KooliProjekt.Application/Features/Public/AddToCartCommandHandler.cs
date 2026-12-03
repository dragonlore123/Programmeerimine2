using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, OperationResult<OrderDto>>
    {
        private const int MaxQuantity = 1000;

        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public AddToCartCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OrderDto>> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderDto>();

            var userId = _userProvider.GetUserId();
            var user = userId == null ? null : await _context.Users.FindAsync(new object[] { userId.Value }, cancellationToken);
            if (user == null)
            {
                return result.AddError("User not found");
            }

            var product = await _context.Products.FindAsync(new object[] { request.ProductId }, cancellationToken);

            // Kui korvi veel pole, luuakse uus tellimus staatusega New.
            // Nimi, e-post ja aadress täidetakse vormistamisel.
            var cart = await PublicOrders.FindCartAsync(_context, user.Id, cancellationToken);
            if (cart == null)
            {
                cart = new Order
                {
                    OrderDate = System.DateTime.Now,
                    CustomerName = user.UserName,
                    CustomerEmail = "",
                    ShippingAddress = "",
                    Status = OrderStatus.New,
                    User = user
                };
                _context.Orders.Add(cart);
            }

            // Kui toode on juba korvis, suurendatakse kogust, mitte ei lisata teist rida
            var item = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);
            if (item != null)
            {
                if (item.Quantity + request.Quantity > MaxQuantity)
                {
                    return result.AddPropertyError(nameof(request.Quantity), "Total quantity of one product cannot exceed " + MaxQuantity + ".");
                }

                item.Quantity += request.Quantity;
            }
            else
            {
                cart.Items.Add(new OrderItem
                {
                    Product = product,
                    Quantity = request.Quantity,
                    UnitPrice = product.Price
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            result.Value = await PublicOrders.LoadOrderAsync(_context, user.Id, cart.Id, cancellationToken);
            return result;
        }
    }
}
