using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.ValueObjects.Shared;

public sealed class PageResponse<T> : ValueObject, IAudit
{
    private PageResponse(
        IEnumerable<T> data,
        int pageNumber,
        int pageSize,
        int totalPages,
        int totalRecords
    )
    {
        Data = data;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = totalPages;
        TotalRecords = totalRecords;
    }

    public IEnumerable<T> Data { get; private init; }
    public int PageNumber { get; private init; }
    public int PageSize { get; private init; }
    public int TotalPages { get; private init; }
    public int TotalRecords { get; private init; }
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
    public DateTime CreatedAt { get; private init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private init; } = DateTime.UtcNow;

    public static PageResponse<T> Create(
        IEnumerable<T> data,
        int pageNumber,
        int pageSize,
        int totalPages,
        int totalRecords
    )
    {
        //TODO : Validate inputs
        PageResponse<T> pageResponse = new PageResponse<T>(
            data,
            pageNumber,
            pageSize,
            totalPages,
            totalRecords
        );

        //TODO : Raise domain event

        return pageResponse;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Data;
        yield return PageNumber;
        yield return PageSize;
        yield return TotalPages;
        yield return TotalRecords;
        yield return HasNextPage;
        yield return HasPreviousPage;
        yield return CreatedAt;
        yield return UpdatedAt;
    }
}
