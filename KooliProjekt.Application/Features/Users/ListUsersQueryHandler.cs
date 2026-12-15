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

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListUsersQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserDto>>();

            if (ReturnsNothing(request))
            {
                result.Value = PagedResult<UserDto>.Empty(request.Page, request.PageSize);
                return result;
            }

            IQueryable<User> query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                var userName = request.UserName.Trim();
                query = query.Where(user => user.UserName.Contains(userName));
            }

            if (request.IsAdmin.HasValue)
            {
                query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
            }

            if (request.HasOrders.HasValue)
            {
                query = request.HasOrders.Value
                    ? query.Where(user => user.Orders.Any())
                    : query.Where(user => !user.Orders.Any());
            }

            if (request.MinOrderCount.HasValue)
            {
                query = query.Where(user => user.Orders.Count >= request.MinOrderCount.Value);
            }

            if (request.MaxOrderCount.HasValue)
            {
                query = query.Where(user => user.Orders.Count <= request.MaxOrderCount.Value);
            }

            result.Value = await query
                .OrderBy(user => user.UserName)
                .Select(user => new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    IsAdmin = user.IsAdmin,
                    OrderCount = user.Orders.Count
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }

        private static bool ReturnsNothing(ListUsersQuery request)
        {
            if (request.MinOrderCount > request.MaxOrderCount)
            {
                return true;
            }

            if (request.HasOrders == false && request.MinOrderCount > 0)
            {
                return true;
            }

            if (request.HasOrders == true && request.MaxOrderCount == 0)
            {
                return true;
            }

            return false;
        }
    }
}
