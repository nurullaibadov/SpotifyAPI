using AutoMapper;
using BCrypt.Net;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Enums;
using SpotifyApi.Domain.Interfaces;
namespace SpotifyApi.Application.Services;
public class AuthService : IAuthService {
    private readonly IUnitOfWork _uow; private readonly ITokenService _token;
    public AuthService(IUnitOfWork uow, ITokenService token) { _uow = uow; _token = token; }
    public async Task<GenericResult<TokenDto>> LoginAsync(LoginDto dto) {
        var user = await _uow.Users.GetFirstOrDefaultAsync(u => u.Email == dto.Email);
        if(user == null || !BCrypt.Verify(dto.Password, user.PasswordHash)) return GenericResult<TokenDto>.Failure("Hatali giris");
        return GenericResult<TokenDto>.Success(_token.GenerateTokens(user));
    }
    public async Task<GenericResult<TokenDto>> RegisterAsync(RegisterDto dto) {
        if(await _uow.Users.AnyAsync(u => u.Email == dto.Email)) return GenericResult<TokenDto>.Failure("Email mevcut");
        var user = new Domain.Entities.User { Email = dto.Email, UserName = dto.UserName, PasswordHash = BCrypt.HashPassword(dto.Password), FirstName = dto.FirstName, LastName = dto.LastName };
        await _uow.Users.AddAsync(user); await _uow.SaveChangesAsync();
        return GenericResult<TokenDto>.Success(_token.GenerateTokens(user));
    }
    public async Task<GenericResult> ForgotPasswordAsync(ForgotPasswordDto dto) => GenericResult<DTOs.TokenDto>.Success(new TokenDto());
}
