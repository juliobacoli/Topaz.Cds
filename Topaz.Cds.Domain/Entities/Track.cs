namespace Topaz.Cds.Domain.Entities;

public class Track
{
    public Guid Id { get; set; }
    public Guid CdId { get; set; }
    public Cd? Cd { get; set; }
    public required string Name { get; set; }
    public int DurationSeconds { get; set; } 
}