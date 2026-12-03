using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
    {
        public CheckoutCommandValidator()
        {
            RuleFor(x => x.CustomerName)
                .NotEmpty().WithMessage("CustomerName is required.")
                .MaximumLength(100).WithMessage("CustomerName must not exceed 100 characters.");

            RuleFor(x => x.CustomerEmail)
                .NotEmpty().WithMessage("CustomerEmail is required.")
                .MaximumLength(100).WithMessage("CustomerEmail must not exceed 100 characters.")
                .EmailAddress().WithMessage("CustomerEmail is not a valid e-mail address.");

            RuleFor(x => x.ShippingAddress)
                .NotEmpty().WithMessage("ShippingAddress is required.")
                .MaximumLength(300).WithMessage("ShippingAddress must not exceed 300 characters.");
        }
    }
}
