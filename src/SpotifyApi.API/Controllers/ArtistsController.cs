using Microsoft.AspNetCore.Mvc;
using SpotifyApi.Application.DTOs;
using SpotifyApi.Application.Interfaces;
using SpotifyApi.Domain.Common;
namespace SpotifyApi.API.Controllers;
[Route("api/[controller]"), ApiController]
public class ArtistsController : ControllerBase {
    private readonly IArtistService _artist;
    public ArtistsController(IArtistService artist) { _artist = artist; }
    [HttpGet] public async Task<IActionResult> GetAll([FromQuery] PaginationParams p) => Ok(await _artist.GetAllAsync(p));
}
