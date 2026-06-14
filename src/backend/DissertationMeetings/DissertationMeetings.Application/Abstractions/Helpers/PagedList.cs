namespace DissertationMeetings.Application.Abstractions.Helpers;

public sealed class PagedList<T>
{
    public int Page { get; private set; }
    public int PageSize { get; private set; }
    public int TotalCount { get; private set; }
    public int TotalPagesCount { get; private set; }

    public IEnumerable<T> Items { get; private set; }

    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPagesCount;

    private PagedList(
        int page, 
        int pageSize, 
        int totalCount, 
        int totalPagesCount, 
        IEnumerable<T> items)
    {
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPagesCount = totalPagesCount;
        Items = items;
    }

    public static PagedList<T> Create(int page, int pageSize, int totalCount, IEnumerable<T> items)
    {
        return new PagedList<T>(
            page,
            pageSize,
            totalCount,
            (totalCount / pageSize) + (totalCount % pageSize != 0 ? 1 : 0),
            items);
    }
}
