using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ShopProductsQueryHandler : IRequestHandler<ShopProductsQuery, OperationResult<PagedResult<ProductListItemDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ShopProductsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<ProductListItemDto>>> Handle(ShopProductsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ProductListItemDto>>();

            // Hinnavahemiku algus on suurem kui lõpp - ükski toode ei sobi
            if (request.MinPrice > request.MaxPrice)
            {
                result.Value = PagedResult<ProductListItemDto>.Empty(request.Page, request.PageSize);
                return result;
            }

            IQueryable<Product> query = _context.Products.AsNoTracking();

            if (request.CategoryId.HasValue)
            {
                query = query.Where(product => product.CategoryId == request.CategoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(product => product.Name.Contains(search) || product.Description.Contains(search));
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(product => product.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(product => product.Price <= request.MaxPrice.Value);
            }

            result.Value = await query
                .OrderBy(product => product.Name)
                .Select(product => new ProductListItemDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    CategoryName = product.Category.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
