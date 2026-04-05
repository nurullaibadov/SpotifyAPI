using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
namespace SpotifyApi.API.Controllers;
[Route("api/[controller]"), ApiController, Authorize]
public class FavoritesController : ControllerBase {
    private readonly IFavoriteService _fav;
    public FavoritesController(IFavoriteService fav) { _fav = fav; }
    [HttpGet] public async Task<IActionResult> Get([FromQuery] PaginationParams p) {
        var id = Guid.Parse(User.FindFirst("nameid")!.Value); return Ok(await _fav.GetFavoritesAsync(id, p));
    }
    [HttpPost("{songId}")] public async Task<IActionResult> Add(Guid songId) {
        var id = Guid.Parse(User.FindFirst("nameid")!.Value); return Ok(await _fav.AddFavoriteAsync(id, songId));
    }
}
