using FluentValidation;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
    {
        public ListUsersQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.MinOrderCount).GreaterThanOrEqualTo(0).When(x => x.MinOrderCount.HasValue);
            RuleFor(x => x.MaxOrderCount).GreaterThanOrEqualTo(0).When(x => x.MaxOrderCount.HasValue);
        }
    }
}
