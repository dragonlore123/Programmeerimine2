using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public record GetUserQuery(int Id) : IRequest<OperationResult<UserDto>>;
}
