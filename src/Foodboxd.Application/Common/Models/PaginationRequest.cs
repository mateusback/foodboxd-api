namespace Foodboxd.Application.Common.Models;

public record PaginationRequest(int Page = 1, int PageSize = 20)
{
    public int NormalizedPage => Page < 1 ? 1 : Page;
    public int NormalizedPageSize => PageSize switch
    {
        < 1 => 20,
        > 50 => 50,
        _ => PageSize
    };
}
