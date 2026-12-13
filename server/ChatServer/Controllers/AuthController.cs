using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatServer.Data;
using ChatServer.Models;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using ChatServer.Services;



namespace ChatServer.Controllers
{
    [ApiController]
    [Route("api")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<User> _hasher;
        private readonly TokenService _token;

        public AuthController(
            AppDbContext db,
            IPasswordHasher<User> hasher,
            TokenService token)
        {
            _db = db;
            _hasher = hasher;
            _token = token;
        }

        // ***************************************************
        // REGISTER ROUTE
        // ***************************************************
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestUser req)
        {
            if (req.Username is null || !Regex.IsMatch(req.Username, @"^[A-Za-z0-9_]{3,20}$"))
                return BadRequest(new { error = "Username must be 3-20 letters, numbers or _" });

            if (string.IsNullOrWhiteSpace(req.DisplayName))
                return BadRequest(new { error = "Display name is required" });

            if (req.Password is null || req.Password.Length < 8)
                return BadRequest(new { error = "Password must be at least 8 characters" });

            var user = new User
            {
                Username = req.Username,
                DisplayName = req.DisplayName.Trim(),
                CreatedAt = DateTime.UtcNow,
            };

            user.PasswordHash = _hasher.HashPassword(user, req.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Created($"/api/users/{user.Username}",
            new { id = user.ID, username = user.Username, displayName = user.DisplayName });
        }


        // ***************************************************
        // LOGIN ROUTE
        // ***************************************************
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestUser req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
            if (user is null)
            {
                return Unauthorized(new { error = "Wrong User Name!" });
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(new { error = "Wrong username or password" });

            return Ok(new
            {
                token = _token.CreateToken(user),
                user = new { id = user.ID, username = user.Username, displayName = user.DisplayName },
            });
        }
    }
}