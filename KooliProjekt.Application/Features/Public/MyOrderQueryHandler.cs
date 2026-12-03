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
    public class MyOrderQueryHandler : IRequestHandler<MyOrderQuery, OperationResult<OrderDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public MyOrderQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OrderDto>> Handle(MyOrderQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            // Teise kasutaja tellimus annab sama vastuse kui olematu tellimus (404)
            result.Value = await PublicOrders.LoadOrderAsync(_context, userId.Value, request.Id, cancellationToken);
            return result;
        }
    }
}
