using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        // Tühi tulemus olukordadeks, kus filtrite järgi ei saa ükski rida sobida
        public static PagedResult<T> Empty(int page, int pageSize)
        {
            return new PagedResult<T>
            {
                CurrentPage = page < 1 ? 1 : page,
                PageSize = pageSize,
                RowCount = 0,
                PageCount = 0
            };
        }
    }
}
