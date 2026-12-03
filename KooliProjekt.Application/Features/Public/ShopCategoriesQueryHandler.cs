using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ShopCategoriesQueryHandler : IRequestHandler<ShopCategoriesQuery, OperationResult<IList<CategoryDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ShopCategoriesQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<IList<CategoryDto>>> Handle(ShopCategoriesQuery request, CancellationToken cancellationToken)
        {
            // Poes näidatakse ainult kategooriaid, kus on tooteid
            var categories = await _context.Categories
                .AsNoTracking()
                .Where(category => category.Products.Any())
                .OrderBy(category => category.Name)
                .Select(category => new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    ProductCount = category.Products.Count
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<IList<CategoryDto>> { Value = categories };
        }
    }
}
