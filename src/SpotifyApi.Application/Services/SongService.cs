using AutoMapper;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Enums;
using SpotifyApi.Domain.Interfaces;
namespace SpotifyApi.Application.Services;
public class SongService : ISongService {
    private readonly IUnitOfWork _uow; private readonly IMapper _map;
    public SongService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }
    public async Task<GenericResult<PagedResult<SongDto>>> GetAllAsync(PaginationParams p) {
        var res = await _uow.Songs.GetPagedAsync(p, s => s.Status == SongStatus.Published, q => q.OrderByDescending(s => s.PlayCount), s => s.Artist);
        return GenericResult<PagedResult<SongDto>>.Success(new PagedResult<SongDto> { Items = _map.Map<List<SongDto>>(res.Items), TotalCount = res.TotalCount, PageNumber = res.PageNumber, PageSize = res.PageSize });
    }
    public async Task<GenericResult<SongDto>> GetByIdAsync(Guid id) {
        var s = await _uow.Songs.GetByIdAsync(id, s => s.Artist);
        return s == null ? GenericResult<SongDto>.Failure("Bulunamadi") : GenericResult<SongDto>.Success(_map.Map<SongDto>(s));
    }
}
