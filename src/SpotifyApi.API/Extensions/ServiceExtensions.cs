using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Application.Services;
using SpotifyApi.Domain.Interfaces;
using SpotifyApi.Infrastructure.Data;
using SpotifyApi.Infrastructure.Repositories;
using System.Text;
namespace SpotifyApi.API.Extensions;
public static class ServiceExtensions {
    public static void AddInfra(this IServiceCollection s, IConfiguration c) {
        s.AddDbContext<AppDbContext>(o => o.UseSqlServer(c.GetConnectionString("Default")));
        s.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        s.AddScoped<IUnitOfWork, UnitOfWork>();
    }
    public static void AddAppServices(this IServiceCollection s) {
        s.AddScoped<IAuthService, AuthService>(); s.AddScoped<ITokenService, TokenService>();
        s.AddScoped<ISongService, SongService>(); s.AddScoped<IArtistService, ArtistService>();
        s.AddScoped<IPlaylistService, PlaylistService>(); s.AddScoped<IFavoriteService, FavoriteService>();
        s.AddScoped<IAdminService, AdminService>();
        s.AddAutoMapper(typeof(SpotifyApi.Application.Mappings.MappingProfile));
    }
    public static void AddJwt(this IServiceCollection s, IConfiguration c) {
        s.AddAuthentication(o => { o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; })
        .AddJwtBearer(o => { o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true, ValidIssuer = c["JwtSettings:Issuer"], ValidAudience = c["JwtSettings:Audience"], IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(c["JwtSettings:Secret"]!)) }; });
    }
    public static void AddSwaggerJwt(this IServiceCollection s) {
        s.AddSwaggerGen(c => { c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", In = ParameterLocation.Header, Type = SecuritySchemeType.ApiKey, Scheme = "Bearer" }); c.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } }); });
    }
}
