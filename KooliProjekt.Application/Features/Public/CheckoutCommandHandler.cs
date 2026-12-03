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
    public class CheckoutCommandHandler : IRequestHandler<CheckoutCommand, OperationResult<OrderDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public CheckoutCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OrderDto>> Handle(CheckoutCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var cart = await PublicOrders.FindCartAsync(_context, userId.Value, cancellationToken);
            if (cart == null || cart.Items.Count == 0)
            {
                return result.AddError("Your cart is empty.");
            }

            cart.CustomerName = request.CustomerName.Trim();
            cart.CustomerEmail = request.CustomerEmail.Trim();
            cart.ShippingAddress = request.ShippingAddress.Trim();
            cart.OrderDate = System.DateTime.Now;

            // Makse on selles projektis simuleeritud: vormistatud tellimus on kohe makstud
            cart.Status = OrderStatus.Paid;

            await _context.SaveChangesAsync(cancellationToken);

            result.Value = await PublicOrders.LoadOrderAsync(_context, userId.Value, cart.Id, cancellationToken);
            return result;
        }
    }
}
