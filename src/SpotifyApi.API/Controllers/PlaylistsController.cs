using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
namespace SpotifyApi.API.Controllers;
[Route("api/[controller]"), ApiController, Authorize]
public class PlaylistsController : ControllerBase {
    private readonly IPlaylistService _pl;
    public PlaylistsController(IPlaylistService pl) { _pl = pl; }
    [HttpGet("my")] public async Task<IActionResult> GetMy([FromQuery] PaginationParams p) {
        var id = Guid.Parse(User.FindFirst("nameid")!.Value); return Ok(await _pl.GetUserPlaylistsAsync(id, p));
    }
    [HttpPost("{plId}/songs/{songId}")] public async Task<IActionResult> AddSong(Guid plId, Guid songId) {
        var id = Guid.Parse(User.FindFirst("nameid")!.Value); return Ok(await _pl.AddSongAsync(plId, id, songId));
    }
}
