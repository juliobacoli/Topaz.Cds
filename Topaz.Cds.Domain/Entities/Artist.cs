namespace Topaz.Cds.Domain.Entities;

public class Artist
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public ICollection<Cd> Cds { get; set; } = new List<Cd>();
}
