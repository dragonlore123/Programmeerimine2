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
    public class MyCartQueryHandler : IRequestHandler<MyCartQuery, OperationResult<OrderDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public MyCartQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OrderDto>> Handle(MyCartQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var cart = await PublicOrders.FindCartAsync(_context, userId.Value, cancellationToken);

            // Tühi ostukorv ei ole viga: tagastame tühja korvi, mitte 404
            result.Value = cart == null
                ? new OrderDto { Status = OrderStatus.New, UserId = userId }
                : await PublicOrders.LoadOrderAsync(_context, userId.Value, cart.Id, cancellationToken);

            return result;
        }
    }
}
