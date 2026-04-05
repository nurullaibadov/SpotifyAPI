using AutoMapper;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Interfaces;
namespace SpotifyApi.Application.Services;
public class ArtistService : IArtistService {
    private readonly IUnitOfWork _uow; private readonly IMapper _map;
    public ArtistService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }
    public async Task<GenericResult<PagedResult<ArtistDto>>> GetAllAsync(PaginationParams p) {
        var res = await _uow.Artists.GetPagedAsync(p, ord: q => q.OrderByDescending(a => a.FollowerCount));
        return GenericResult<PagedResult<ArtistDto>>.Success(new PagedResult<ArtistDto> { Items = _map.Map<List<ArtistDto>>(res.Items), TotalCount = res.TotalCount, PageNumber = res.PageNumber, PageSize = res.PageSize });
    }
}
