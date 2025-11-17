namespace Topaz.Cds.Application.DTOs;

public class CdDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } 
    public Guid ArtistId { get; set; }
    public Guid GenreId { get; set; }
    public string ArtistName { get; set; }
    public string GenreName { get; set; } 
    //public string TotalDuration { get; set; } 
    public List<TrackDto> Tracks { get; set; }
    public DateTime CreatedAt { get; set; }
    //public DateTime? UpdatedAt { get; set; }
}
