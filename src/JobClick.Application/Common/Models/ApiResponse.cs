namespace JobClick.Application.Common.Models;

/// <summary>Standard single-resource envelope: <c>{ "data": ... }</c> (API Contract §2).</summary>
public class ApiResponse<T>
{
    public T Data { get; init; } = default!;

    public ApiResponse() { }
    public ApiResponse(T data) => Data = data;

    public static ApiResponse<T> Ok(T data) => new(data);
}

/// <summary>Standard paginated list envelope (API Contract §2). <c>page</c> is 1-based.</summary>
public class PaginatedResult<T>
{
    public IReadOnlyList<T> Data { get; init; } = Array.Empty<T>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages { get; init; }

    public PaginatedResult() { }

    public PaginatedResult(IReadOnlyList<T> data, int page, int pageSize, int totalItems)
    {
        Data = data;
        Page = page;
        PageSize = pageSize;
        TotalItems = totalItems;
        TotalPages = pageSize <= 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);
    }
}

/// <summary>Uniform list query params: <c>?page=1&amp;pageSize=20&amp;sort=field,-other&amp;q=keyword</c>.</summary>
public class PageQuery
{
    private const int MaxPageSize = 100;
    private int _pageSize = 20;
    private int _page = 1;

    public int Page { get => _page; set => _page = value < 1 ? 1 : value; }
    public int PageSize { get => _pageSize; set => _pageSize = value is < 1 or > MaxPageSize ? 20 : value; }
    public string? Sort { get; set; }
    public string? Q { get; set; }
}
