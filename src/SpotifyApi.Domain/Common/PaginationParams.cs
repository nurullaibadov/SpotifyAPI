namespace SpotifyApi.Domain.Common;
public class PaginationParams {
    private int _pageSize = 20;
    private int _pageNumber = 1;
    public int PageNumber { get => _pageNumber < 1 ? 1 : _pageNumber; set => _pageNumber = value; }
    public int PageSize { get => _pageSize > 50 ? 50 : _pageSize < 1 ? 1 : _pageSize; set => _pageSize = value; }
    public string? SearchTerm { get; set; }
}
public class PagedResult<T> {
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
