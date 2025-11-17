namespace Topaz.Cds.Application.DTOs;

public class UpdateCdRequest
{
    public string Title { get; set; }
    public Guid ArtistId { get; set; }
    public Guid GenreId { get; set; }
    public List<UpdateTrackRequest> Tracks { get; set; }
}