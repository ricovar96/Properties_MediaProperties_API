namespace Properties_MediaProperties_API.Models;

public sealed class PagedResult<T>
{
    public List<T> Items { get; set; } = new();

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalPages
    {
        get
        {
            if (PageSize <= 0) return 0;
            return (int)Math.Ceiling(TotalCount / (double)PageSize);
        }
    }
}
