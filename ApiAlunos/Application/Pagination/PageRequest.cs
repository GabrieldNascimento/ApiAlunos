using ApiAlunos.Exceptions.InvalidData;

namespace ApiAlunos.Application.Pagination
{
    /// <summary>
    /// Represents a pagination request,
    /// encapsulating page number and page size validation.
    /// </summary>
    public sealed class PageRequest
    {
        public int Page { get; private set; }
        public int PageSize { get; private set; }

        public int Offset =>
            (Page - 1) * PageSize;

        public PageRequest(int page, int pageSize) {
            SetPage(page);
            SetPageSize(pageSize);
        }

        private void SetPage(int page) {
            if (page < 1)
                throw new InvalidPageException();
            Page = page;
        }

        private void SetPageSize(int pageSize) {
            if (pageSize < 1 || pageSize > 50)
                throw new InvalidPageSizeException();
            PageSize = pageSize;
        }
    }
}
