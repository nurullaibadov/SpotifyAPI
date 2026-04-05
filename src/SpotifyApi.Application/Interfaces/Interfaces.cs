using SpotifyApi.Application.DTOs;
namespace SpotifyApi.Application.Interfaces;
public interface IAuthService { Task<GenericResult<TokenDto>> LoginAsync(LoginDto dto); Task<GenericResult<TokenDto>> RegisterAsync(RegisterDto dto); Task<GenericResult> ForgotPasswordAsync(ForgotPasswordDto dto); }
public interface ISongService { Task<GenericResult<PagedResult<SongDto>>> GetAllAsync(PaginationParams p); Task<GenericResult<SongDto>> GetByIdAsync(Guid id); }
public interface IArtistService { Task<GenericResult<PagedResult<ArtistDto>>> GetAllAsync(PaginationParams p); }
public interface IPlaylistService { Task<GenericResult<PagedResult<PlaylistDto>>> GetUserPlaylistsAsync(Guid userId, PaginationParams p); Task<GenericResult> AddSongAsync(Guid plId, Guid userId, Guid songId); }
public interface IFavoriteService { Task<GenericResult> AddFavoriteAsync(Guid userId, Guid songId); Task<GenericResult<PagedResult<SongDto>>> GetFavoritesAsync(Guid userId, PaginationParams p); }
public interface IAdminService { Task<GenericResult<AdminDashboardDto>> GetDashboardAsync(); }
public interface ITokenService { TokenDto GenerateTokens(Domain.Entities.User user); }
