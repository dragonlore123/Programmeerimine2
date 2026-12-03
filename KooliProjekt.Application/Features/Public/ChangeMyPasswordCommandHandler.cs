using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPasswordCommandHandler : IRequestHandler<ChangeMyPasswordCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public ChangeMyPasswordCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.GetUserId();
            var user = userId == null ? null : await _context.Users.FindAsync(new object[] { userId.Value }, cancellationToken);
            if (user == null)
            {
                return result.AddError("User not found");
            }

            if (!PasswordHelper.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return result.AddPropertyError(nameof(request.CurrentPassword), "Current password is not correct.");
            }

            user.PasswordHash = PasswordHelper.Hash(request.NewPassword);
            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
