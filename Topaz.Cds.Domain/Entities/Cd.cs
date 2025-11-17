namespace Topaz.Cds.Domain.Entities;

public class Cd
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public Guid ArtistId { get; set; }
    public Artist? Artist { get; set; }
    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }
    public ICollection<Track> Tracks { get; set; } 
    public DateTime CreatedAt { get; set; }
}