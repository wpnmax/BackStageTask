namespace BackStageAbfStore.Api.Models;

public sealed class PaginatedResult<T>
{
    public required ICollection<T> Items { get; init; } = new List<T>();
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public required int TotalCount { get; init; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
