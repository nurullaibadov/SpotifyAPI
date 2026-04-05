using AutoMapper;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Interfaces;
namespace SpotifyApi.Application.Services;
public class FavoriteService : IFavoriteService {
    private readonly IUnitOfWork _uow; private readonly IMapper _map;
    public FavoriteService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }
    public async Task<GenericResult> AddFavoriteAsync(Guid userId, Guid songId) {
        if(await _uow.FavoriteSongs.AnyAsync(f => f.UserId == userId && f.SongId == songId)) return GenericResult<SongDto>.Failure("Mevcut");
        await _uow.FavoriteSongs.AddAsync(new Domain.Entities.FavoriteSong { UserId = userId, SongId = songId });
        await _uow.SaveChangesAsync(); return GenericResult<SongDto>.Success(null!);
    }
    public async Task<GenericResult<PagedResult<SongDto>>> GetFavoritesAsync(Guid userId, PaginationParams p) {
        var res = await _uow.FavoriteSongs.GetPagedAsync(p, f => f.UserId == userId, q => q.OrderByDescending(f => f.CreatedDate), f => f.Song, f => f.Song.Artist);
        var songs = res.Items.Select(f => _map.Map<SongDto>(f.Song)).ToList();
        return GenericResult<PagedResult<SongDto>>.Success(new PagedResult<SongDto> { Items = songs, TotalCount = res.TotalCount, PageNumber = res.PageNumber, PageSize = res.PageSize });
    }
}
