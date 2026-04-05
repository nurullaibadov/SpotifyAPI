using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
namespace SpotifyApi.API.Controllers;
[Route("api/[controller]"), ApiController]
public class SongsController : ControllerBase {
    private readonly ISongService _song;
    public SongsController(ISongService song) { _song = song; }
    [HttpGet] public async Task<IActionResult> GetAll([FromQuery] PaginationParams p) => Ok(await _song.GetAllAsync(p));
    [HttpGet("{id}")] public async Task<IActionResult> Get(Guid id) => Ok(await _song.GetByIdAsync(id));
}
