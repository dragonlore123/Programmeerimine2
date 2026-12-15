using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Kasutajanime osa järgi otsimine
        public string UserName { get; set; }

        // Kindel väärtus
        public bool? IsAdmin { get; set; }

        // Tellimuste arvu vahemik
        public int? MinOrderCount { get; set; }
        public int? MaxOrderCount { get; set; }

        // Erijuht: true - kasutajal on tellimusi, false - pole ühtegi tellimust
        public bool? HasOrders { get; set; }
    }
}
