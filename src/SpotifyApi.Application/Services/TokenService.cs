using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Entities;
namespace SpotifyApi.Application.Services;
public class TokenService : ITokenService {
    private readonly IConfiguration _cfg;
    public TokenService(IConfiguration cfg) { _cfg = cfg; }
    public TokenDto GenerateTokens(User user) {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Role, user.Role.ToString()) };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["JwtSettings:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer: _cfg["JwtSettings:Issuer"], audience: _cfg["JwtSettings:Audience"], claims: claims, expires: DateTime.UtcNow.AddHours(1), signingCredentials: creds);
        var rBytes = new byte[64]; using var rng = RandomNumberGenerator.Create(); rng.GetBytes(rBytes);
        return new TokenDto { AccessToken = new JwtSecurityTokenHandler().WriteToken(token), RefreshToken = Convert.ToBase64String(rBytes) };
    }
}
