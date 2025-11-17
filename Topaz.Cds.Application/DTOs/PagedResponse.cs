namespace Topaz.Cds.Application.DTOs;

public class PagedResponse<T>
{
    public List<T> Items { get; set; }
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    public bool HasNext => (Page * PageSize) < Total;
    public bool HasPrev => Page > 1;
}