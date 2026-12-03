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
    public class ChangeCartItemCommandHandler : IRequestHandler<ChangeCartItemCommand, OperationResult<OrderDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public ChangeCartItemCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OrderDto>> Handle(ChangeCartItemCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var cart = await PublicOrders.FindCartAsync(_context, userId.Value, cancellationToken);
            var item = cart?.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
            if (item == null)
            {
                return result.AddPropertyError(nameof(request.ProductId), "This product is not in your cart.");
            }

            if (request.Quantity == 0)
            {
                _context.OrderItems.Remove(item);
            }
            else
            {
                item.Quantity = request.Quantity;
            }

            await _context.SaveChangesAsync(cancellationToken);

            result.Value = await PublicOrders.LoadOrderAsync(_context, userId.Value, cart.Id, cancellationToken);
            return result;
        }
    }
}
