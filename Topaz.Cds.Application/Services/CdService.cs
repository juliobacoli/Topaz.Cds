using AutoMapper;
using Topaz.Cds.Application.DTOs;
using Topaz.Cds.Application.Interfaces;
using Topaz.Cds.Domain.Entities;
using Topaz.Cds.Domain.Interfaces;

namespace Topaz.Cds.Application.Services;

public class CdService : ICdService
{
    private readonly ICdRepository _cdRepository;
    private readonly IMapper _mapper;

    public CdService(ICdRepository cdRepository, IMapper mapper)
    {
        _cdRepository = cdRepository;
        _mapper = mapper;
    }

    public async Task<List<CdDto>> GetAllAsync(string? title, Guid? artistId, Guid? genreId)
    {
        var cds = await _cdRepository.GetAllAsync(title, artistId, genreId);
        return _mapper.Map<List<CdDto>>(cds);
    }

    public async Task<CdDto?> GetByIdAsync(Guid id)
    {
        var cd = await _cdRepository.GetByIdAsync(id);
        return cd is null ? null : _mapper.Map<CdDto>(cd);
    }

    public async Task<CdDto?> CreateAsync(CreateCdRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || request.Tracks.Count == 0)
            return null;

        var artistExists = await _cdRepository.ArtistExistsAsync(request.ArtistId);
        var genreExists = await _cdRepository.GenreExistsAsync(request.GenreId);

        if (!artistExists || !genreExists)
            return null;

        var cd = _mapper.Map<Cd>(request);
        await _cdRepository.AddAsync(cd);
        return _mapper.Map<CdDto>(cd);
    }

    public async Task<CdDto?> UpdateAsync(Guid id, UpdateCdRequest request)
    {
        var existing = await _cdRepository.GetByIdAsync(id);
        if (existing is null)
            return null;

        // atualiza propriedades principais
        _mapper.Map(request, existing);

        await _cdRepository.UpdateAsync(existing);
        return _mapper.Map<CdDto>(existing);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var cd = await _cdRepository.GetByIdAsync(id);
        if (cd is null)
            return false;

        await _cdRepository.DeleteAsync(cd);
        return true;
    }
}
