namespace Hermandad.BackEnd.Core.Domain.Models
{
    public class PagedQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public string? SortField { get; set; }
        public string SortDirection { get; set; } = "asc";
    }
}