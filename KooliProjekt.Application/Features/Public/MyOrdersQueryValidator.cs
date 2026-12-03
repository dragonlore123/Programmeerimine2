using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOrdersQueryValidator : AbstractValidator<MyOrdersQuery>
    {
        public MyOrdersQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }
}
