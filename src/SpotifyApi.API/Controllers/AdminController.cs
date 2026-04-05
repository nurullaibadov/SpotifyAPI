using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpotifyApi.Application.Interfaces;
namespace SpotifyApi.API.Controllers;
[Route("api/admin/[controller]"), ApiController, Authorize(Roles = "Admin")]
public class AdminController : ControllerBase {
    private readonly IAdminService _admin;
    public AdminController(IAdminService admin) { _admin = admin; }
    [HttpGet("dashboard")] public async Task<IActionResult> Dashboard() => Ok(await _admin.GetDashboardAsync());
}
