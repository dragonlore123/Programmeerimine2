using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Users
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.")
                .Custom((id, context) =>
                {
                    // Admin ei saa iseennast kustutada
                    if (userProvider.GetUserId() == id)
                    {
                        context.AddFailure("Id", "You cannot delete your own account.");
                        return;
                    }

                    var user = dbContext.Users.Where(u => u.Id == id).Select(u => new { u.IsAdmin }).FirstOrDefault();
                    if (user != null && user.IsAdmin && !dbContext.Users.Any(u => u.IsAdmin && u.Id != id))
                    {
                        context.AddFailure("Id", "At least one administrator must remain.");
                    }
                });
        }
    }
}
