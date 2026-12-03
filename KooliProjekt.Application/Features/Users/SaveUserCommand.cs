using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int Id { get; set; }
        public string UserName { get; set; }

        // Uuel kasutajal kohustuslik, olemasoleval tühi = parool jääb samaks
        public string Password { get; set; }

        public bool IsAdmin { get; set; }
    }
}
