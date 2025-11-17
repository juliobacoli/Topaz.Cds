namespace Topaz.Cds.Application.DTOs;

public class SearchCdsRequest
{
    public string? Title { get; set; }
    public Guid? ArtistId { get; set; }
    public Guid? GenreId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}