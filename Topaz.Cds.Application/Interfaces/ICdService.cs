using Topaz.Cds.Application.DTOs;

namespace Topaz.Cds.Application.Interfaces;

public interface ICdService
{
    Task<List<CdDto>> GetAllAsync(string? title, Guid? artistId, Guid? genreId);
    Task<CdDto?> GetByIdAsync(Guid id);
    Task<CdDto?> CreateAsync(CreateCdRequest request);
    Task<CdDto?> UpdateAsync(Guid id, UpdateCdRequest request);
    Task<bool> DeleteAsync(Guid id);
}
