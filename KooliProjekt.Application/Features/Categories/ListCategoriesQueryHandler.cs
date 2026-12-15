using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Categories
{
    public class ListCategoriesQueryHandler : IRequestHandler<ListCategoriesQuery, OperationResult<PagedResult<CategoryDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListCategoriesQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<CategoryDto>>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CategoryDto>>();

            if (ReturnsNothing(request))
            {
                result.Value = PagedResult<CategoryDto>.Empty(request.Page, request.PageSize);
                return result;
            }

            IQueryable<Category> query = _context.Categories.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(category => category.Name.Contains(name));
            }

            if (request.IsEmpty.HasValue)
            {
                query = request.IsEmpty.Value
                    ? query.Where(category => !category.Products.Any())
                    : query.Where(category => category.Products.Any());
            }

            if (request.MinProductCount.HasValue)
            {
                query = query.Where(category => category.Products.Count >= request.MinProductCount.Value);
            }

            if (request.MaxProductCount.HasValue)
            {
                query = query.Where(category => category.Products.Count <= request.MaxProductCount.Value);
            }

            result.Value = await query
                .OrderBy(category => category.Name)
                .Select(category => new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    ProductCount = category.Products.Count
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }

        private static bool ReturnsNothing(ListCategoriesQuery request)
        {
            // Vahemiku algus on suurem kui lõpp
            if (request.MinProductCount > request.MaxProductCount)
            {
                return true;
            }

            // Tühjal kategoorial ei saa olla vähemalt üks toode
            if (request.IsEmpty == true && request.MinProductCount > 0)
            {
                return true;
            }

            // Tootega kategoorial ei saa olla 0 toodet
            if (request.IsEmpty == false && request.MaxProductCount == 0)
            {
                return true;
            }

            return false;
        }
    }
}
