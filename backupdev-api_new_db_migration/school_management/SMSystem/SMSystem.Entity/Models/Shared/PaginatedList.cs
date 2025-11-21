using System;

namespace SMSystem.Entity.Models.Shared;

public class PaginatedList<T>
{
    public List<T> Items { get; set; }
    public int PageIndex { get; set; }
    public int TotalPages { get; }
    public int TotalCount { get; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public PaginatedList(List<T> items, int pageIndex, int totalPages, int totalCount)
    {
        Items = items;
        PageIndex = pageIndex;
        TotalPages = totalPages;
        TotalCount = totalCount;

    }
}
