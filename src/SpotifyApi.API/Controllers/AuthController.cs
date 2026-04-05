using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
namespace SpotifyApi.API.Controllers;
[Route("api/[controller]"), ApiController]
public class AuthController : ControllerBase {
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) { _auth = auth; }
    [HttpPost("login")] public async Task<IActionResult> Login(LoginDto d) => Ok(await _auth.LoginAsync(d));
    [HttpPost("register")] public async Task<IActionResult> Register(RegisterDto d) => Ok(await _auth.RegisterAsync(d));
    [HttpPost("forgot-password")] public async Task<IActionResult> Forgot(ForgotPasswordDto d) => Ok(await _auth.ForgotPasswordAsync(d));
}
