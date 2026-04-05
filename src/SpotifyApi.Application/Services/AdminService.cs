using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Interfaces;
namespace SpotifyApi.Application.Services;
public class AdminService : IAdminService {
    private readonly IUnitOfWork _uow;
    public AdminService(IUnitOfWork uow) { _uow = uow; }
    public async Task<GenericResult<AdminDashboardDto>> GetDashboardAsync() {
        return GenericResult<AdminDashboardDto>.Success(new AdminDashboardDto { TotalUsers = await _uow.Users.CountAsync(), TotalSongs = await _uow.Songs.CountAsync(), TotalArtists = await _uow.Artists.CountAsync() });
    }
}
