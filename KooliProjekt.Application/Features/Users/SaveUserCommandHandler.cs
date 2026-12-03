using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveUserCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var user = new User();
            if (request.Id == 0)
            {
                _context.Users.Add(user);
            }
            else
            {
                user = await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
                if (user == null)
                {
                    return result.AddError("Cannot find user with id " + request.Id);
                }
            }

            user.UserName = request.UserName.Trim();
            user.IsAdmin = request.IsAdmin;

            // Parool salvestatakse ainult räsina
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = PasswordHelper.Hash(request.Password);
            }

            await _context.SaveChangesAsync(cancellationToken);

            result.Value = user.Id;
            return result;
        }
    }
}
