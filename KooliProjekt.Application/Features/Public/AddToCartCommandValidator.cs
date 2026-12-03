using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Public
{
    public class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
    {
        public AddToCartCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 1000).WithMessage("Quantity must be between 1 and 1000.");

            RuleFor(x => x.ProductId)
                .Must(productId => dbContext.Products.Any(p => p.Id == productId))
                .WithMessage("The specified product does not exist.");
        }
    }
}
