using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Categories
{
    public class ListCategoriesQuery : IRequest<OperationResult<PagedResult<CategoryDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Nime osa järgi otsimine
        public string Name { get; set; }

        // Toodete arvu vahemik
        public int? MinProductCount { get; set; }
        public int? MaxProductCount { get; set; }

        // Erijuht: true - ainult tühjad kategooriad, false - ainult need, kus on tooteid
        public bool? IsEmpty { get; set; }
    }
}
