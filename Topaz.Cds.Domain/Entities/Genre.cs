namespace Topaz.Cds.Domain.Entities;

public class Genre
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public ICollection<Cd> Cds { get; set; } = new List<Cd>();
}
