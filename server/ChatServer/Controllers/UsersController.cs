using System.Security.Claims;
using ChatServer.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ChatServer.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var idText = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!int.TryParse(idText, out var userId))
            return Unauthorized();

        var user = await db.Users.FindAsync(userId);
        if (user is null)
            return Unauthorized();

        return Ok(new { id = user.ID, username = user.Username, displayName = user.DisplayName });
    }
}