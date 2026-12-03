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
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<MyProfileDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<MyProfileDto>> Handle(MyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MyProfileDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            result.Value = await _context.Users
                .AsNoTracking()
                .Where(user => user.Id == userId)
                .Select(user => new MyProfileDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    IsAdmin = user.IsAdmin,
                    OrderCount = user.Orders.Count(order => order.Status != OrderStatus.New),
                    TotalSpent = user.Orders
                        .Where(order => order.Status != OrderStatus.New)
                        .SelectMany(order => order.Items)
                        .Sum(item => (decimal?)(item.Quantity * item.UnitPrice)) ?? 0
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
