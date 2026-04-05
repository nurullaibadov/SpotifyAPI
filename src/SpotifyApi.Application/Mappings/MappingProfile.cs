using AutoMapper;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Domain.Entities;
namespace SpotifyApi.Application.Mappings;
public class MappingProfile : Profile {
    public MappingProfile() {
        CreateMap<User, UserDto>().ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));
        CreateMap<Artist, ArtistDto>();
        CreateMap<Song, SongDto>().ForMember(d => d.ArtistName, o => o.MapFrom(s => s.Artist.Name));
        CreateMap<Playlist, PlaylistDto>();
    }
}
