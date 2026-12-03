using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class EmptyMyCartCommand : IRequest<OperationResult>, ITransactional
    {
    }
}
