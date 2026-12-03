using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
