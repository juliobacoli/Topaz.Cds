using AutoMapper;
using Topaz.Cds.Application.DTOs;
using Topaz.Cds.Domain.Entities;

namespace Topaz.Cds.Application.Mappings;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        // Requests -> Domain
        CreateMap<CreateCdRequest, Cd>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.Tracks, opt => opt.MapFrom(src => src.Tracks))
            .AfterMap((src, dest) =>
            {
                foreach (var track in dest.Tracks)
                {
                    track.CdId = dest.Id;
                }
            });

        CreateMap<CreateTrackRequest, Track>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

        CreateMap<UpdateCdRequest, Cd>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Tracks, opt => opt.Ignore());

        CreateMap<UpdateTrackRequest, Track>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

        // Domain -> DTO
        CreateMap<Cd, CdDto>()
            .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist != null ? src.Artist.Name : string.Empty))
            .ForMember(dest => dest.GenreName, opt => opt.MapFrom(src => src.Genre != null ? src.Genre.Name : string.Empty));
        //.ForMember(dest => dest.TotalDuration, opt => opt.MapFrom(src => src.Tracks.Sum(t => t.DurationSeconds)));

        CreateMap<Track, TrackDto>();
    }
}