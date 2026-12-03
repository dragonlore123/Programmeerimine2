using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class EmptyMyCartCommandHandler : IRequestHandler<EmptyMyCartCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public EmptyMyCartCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(EmptyMyCartCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            // Kustutatakse ainult käesoleva kasutaja korv (tellimus staatusega New)
            var cart = await PublicOrders.FindCartAsync(_context, userId.Value, cancellationToken);
            if (cart != null)
            {
                _context.Orders.Remove(cart);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
    }
}
