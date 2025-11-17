using Topaz.Cds.Domain.Entities;

namespace Topaz.Cds.Domain.Interfaces;

public interface ICdRepository
{
    Task<List<Cd>> GetAllAsync(string? title = null, Guid? artistId = null, Guid? genreId = null);
    Task<Cd?> GetByIdAsync(Guid id);
    Task AddAsync(Cd cd);
    Task UpdateAsync(Cd cd);
    Task DeleteAsync(Cd cd);
    Task<bool> ArtistExistsAsync(Guid artistId);
    Task<bool> GenreExistsAsync(Guid genreId);
}