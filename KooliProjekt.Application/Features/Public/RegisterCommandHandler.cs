using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public RegisterCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // Avaliku registreerimisega ei saa kunagi admini õigusi
            var user = new User
            {
                UserName = request.UserName.Trim(),
                PasswordHash = PasswordHelper.Hash(request.Password),
                IsAdmin = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int> { Value = user.Id };
        }
    }
}
