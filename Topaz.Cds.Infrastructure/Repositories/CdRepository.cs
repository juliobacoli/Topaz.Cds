using Microsoft.EntityFrameworkCore;
using Topaz.Cds.Domain.Entities;
using Topaz.Cds.Domain.Interfaces;
using Topaz.Cds.Infrastructure.Data;

namespace Topaz.Cds.Infrastructure.Repositories;

public class CdRepository : ICdRepository
{
    private readonly TopazCdsContext _ctx;

    public CdRepository(TopazCdsContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<Cd>> GetAllAsync(string? title = null, Guid? artistId = null, Guid? genreId = null)
    {
        IQueryable<Cd> query = _ctx.Cds
            .AsNoTracking()
            .Include(x => x.Artist)
            .Include(x => x.Genre)
            .Include(x => x.Tracks);

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(x => EF.Functions.Like(x.Title, $"%{title}%"));

        if (artistId.HasValue)
            query = query.Where(x => x.ArtistId == artistId.Value);

        if (genreId.HasValue)
            query = query.Where(x => x.GenreId == genreId.Value);

        return await query
            .OrderBy(x => x.Title)
            .ToListAsync();
    }

    public async Task<Cd?> GetByIdAsync(Guid id)
    {
        var cd = await _ctx.Cds
            .Include(x => x.Artist)
            .Include(x => x.Genre)
            .Include(x => x.Tracks)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (cd is null)
            return null;

        return cd;
    }

    public async Task AddAsync(Cd cd)
    {
        await _ctx.Cds.AddAsync(cd);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Cd cd)
    {
        // No metodo GetByIdAsync eu ja estou trackeando as entidades, entao nao preciso chamar o Update aqui
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(Cd cd)
    {
        _ctx.Cds.Remove(cd);
        await _ctx.SaveChangesAsync();
    }

    public async Task<bool> ArtistExistsAsync(Guid artistId)
    {
        return await _ctx.Artists
            .AsNoTracking()
            .AnyAsync(a => a.Id == artistId);
    }

    public async Task<bool> GenreExistsAsync(Guid genreId)
    {
        return await _ctx.Genres
            .AsNoTracking()
            .AnyAsync(g => g.Id == genreId);
    }
}
