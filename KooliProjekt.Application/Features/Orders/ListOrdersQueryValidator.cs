using FluentValidation;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQueryValidator : AbstractValidator<ListOrdersQuery>
    {
        public ListOrdersQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
            RuleFor(x => x.UserId).GreaterThan(0).When(x => x.UserId.HasValue);
            RuleFor(x => x.Customer).MaximumLength(100);
            RuleFor(x => x.MinTotal).GreaterThanOrEqualTo(0).When(x => x.MinTotal.HasValue);
            RuleFor(x => x.MaxTotal).GreaterThanOrEqualTo(0).When(x => x.MaxTotal.HasValue);
        }
    }
}
