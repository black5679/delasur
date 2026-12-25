namespace DeLaSur.Application.Abstractions.Data;

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));
}

public static class Pagination
{
    public static int Page(int value) => Math.Max(1, value);
    public static int PageSize(int value) => Math.Clamp(value, 1, 100);
}
