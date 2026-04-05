using SpotifyApi.Domain.Common;
namespace SpotifyApi.Application.DTOs;
public class LoginDto { public string Email { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; }
public class RegisterDto { public string UserName { get; set; } = string.Empty; public string Email { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; public string FirstName { get; set; } = string.Empty; public string LastName { get; set; } = string.Empty; }
public class TokenDto { public string AccessToken { get; set; } = string.Empty; public string RefreshToken { get; set; } = string.Empty; }
public class ForgotPasswordDto { public string Email { get; set; } = string.Empty; }
public class ResetPasswordDto { public string Email { get; set; } = string.Empty; public string Token { get; set; } = string.Empty; public string NewPassword { get; set; } = string.Empty; }
public class UserDto { public Guid Id { get; set; } public string UserName { get; set; } = string.Empty; public string Email { get; set; } = string.Empty; public string Role { get; set; } = string.Empty; }
public class SongDto { public Guid Id { get; set; } public string Title { get; set; } = string.Empty; public TimeSpan Duration { get; set; } public long PlayCount { get; set; } public string ArtistName { get; set; } = string.Empty; }
public class ArtistDto { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; public long FollowerCount { get; set; } public bool IsVerified { get; set; } }
public class PlaylistDto { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; public bool IsPublic { get; set; } public List<SongDto> Songs { get; set; } = new(); }
public class AdminDashboardDto { public long TotalUsers { get; set; } public long TotalSongs { get; set; } public long TotalArtists { get; set; } }
public class GenericResult<T> { public bool IsSuccess { get; set; } public string Message { get; set; } = string.Empty; public T? Data { get; set; } public static GenericResult<T> Success(T data) => new() { IsSuccess = true, Data = data }; public static GenericResult<T> Failure(string msg) => new() { IsSuccess = false, Message = msg }; }
