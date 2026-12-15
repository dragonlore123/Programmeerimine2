using FluentValidation;

namespace KooliProjekt.Application.Features.OrderItems
{
    public class ListOrderItemsQueryValidator : AbstractValidator<ListOrderItemsQuery>
    {
        public ListOrderItemsQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.OrderId).GreaterThan(0).When(x => x.OrderId.HasValue);
            RuleFor(x => x.ProductId).GreaterThan(0).When(x => x.ProductId.HasValue);
            RuleFor(x => x.ProductName).MaximumLength(200);
            RuleFor(x => x.MinQuantity).GreaterThanOrEqualTo(1).When(x => x.MinQuantity.HasValue);
            RuleFor(x => x.MaxQuantity).GreaterThanOrEqualTo(1).When(x => x.MaxQuantity.HasValue);
            RuleFor(x => x.MinUnitPrice).GreaterThanOrEqualTo(0).When(x => x.MinUnitPrice.HasValue);
            RuleFor(x => x.MaxUnitPrice).GreaterThanOrEqualTo(0).When(x => x.MaxUnitPrice.HasValue);
        }
    }
}
