using AutoMapper;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Interfaces;
namespace SpotifyApi.Application.Services;
public class PlaylistService : IPlaylistService {
    private readonly IUnitOfWork _uow; private readonly IMapper _map;
    public PlaylistService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }
    public async Task<GenericResult<PagedResult<PlaylistDto>>> GetUserPlaylistsAsync(Guid userId, PaginationParams p) {
        var res = await _uow.Playlists.GetPagedAsync(p, pl => pl.UserId == userId, q => q.OrderByDescending(pl => pl.CreatedDate), pl => pl.PlaylistSongs, pl => pl.PlaylistSongs.Select(ps => ps.Song), pl => pl.PlaylistSongs.Select(ps => ps.Song.Artist));
        var dtos = _map.Map<List<PlaylistDto>>(res.Items);
        return GenericResult<PagedResult<PlaylistDto>>.Success(new PagedResult<PlaylistDto> { Items = dtos, TotalCount = res.TotalCount, PageNumber = res.PageNumber, PageSize = res.PageSize });
    }
    public async Task<GenericResult> AddSongAsync(Guid plId, Guid userId, Guid songId) {
        var pl = await _uow.Playlists.GetByIdAsync(plId); if(pl==null || pl.UserId!=userId) return GenericResult<SongDto>.Failure("Hata");
        if(await _uow.PlaylistSongs.AnyAsync(ps => ps.PlaylistId == plId && ps.SongId == songId)) return GenericResult<SongDto>.Failure("Mevcut");
        await _uow.PlaylistSongs.AddAsync(new Domain.Entities.PlaylistSong { PlaylistId = plId, SongId = songId });
        await _uow.SaveChangesAsync(); return GenericResult<SongDto>.Success(null!);
    }
}
