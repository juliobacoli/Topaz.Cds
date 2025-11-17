namespace Topaz.Cds.Application.DTOs;

public class CreateCdRequest
{
    public string Title { get; set; } 
    public Guid ArtistId { get; set; }
    public Guid GenreId { get; set; }
    public List<CreateTrackRequest> Tracks { get; set; } 
}

