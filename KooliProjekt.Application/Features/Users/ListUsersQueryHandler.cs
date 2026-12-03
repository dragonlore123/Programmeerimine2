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
            IQueryable<User> query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                query = query.Where(user => user.UserName.Contains(request.UserName));
            }

            if (request.IsAdmin.HasValue)
            {
                query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
            }

            var result = new OperationResult<PagedResult<UserDto>>();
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
    }
}
