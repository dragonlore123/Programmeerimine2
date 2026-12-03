using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeCartItemCommandValidator : AbstractValidator<ChangeCartItemCommand>
    {
        public ChangeCartItemCommandValidator()
        {
            RuleFor(x => x.ProductId).GreaterThan(0);
            RuleFor(x => x.Quantity)
                .InclusiveBetween(0, 1000).WithMessage("Quantity must be between 0 and 1000.");
        }
    }
}
