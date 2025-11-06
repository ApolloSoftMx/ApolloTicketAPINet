using ApolloTicket.Api.Data;
using ApolloTicket.Api.Dtos;
using ApolloTicket.Api.Models;
using ApolloTicket.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ApolloTicket.Api.Controllers
{

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwtService;

    public UsersController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _jwtService = new JwtService(config);
    }

    // 🔹 Registro de usuario
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("El correo ya está registrado.");

        // Hash simple de contraseña (puedes mejorar con Identity más adelante)
        dto.Password = HashPassword(dto.Password);
        dto.Created_At = DateTime.UtcNow;

        _db.Users.Add(dto);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Usuario registrado con éxito." });
    }

    // 🔹 Login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null || !VerifyPassword(dto.Password, user.Password))
            return Unauthorized("Credenciales inválidas.");

        var token = _jwtService.GenerateToken(user);
        return Ok(new { token, user = new { user.Id, user.Email, user.Role } });
    }

    // 🔒 Endpoint protegido
    [Authorize(Roles ="user")]
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value
                    ?? User.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

        if (userId == null) return Unauthorized();

        var user = await _db.Users.FindAsync(long.Parse(userId));
        if (user == null) return NotFound();

        return Ok(new { user.Id, user.Name, user.Email, user.Role,orders=user.Orders });
    }

    // Helpers
    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private static bool VerifyPassword(string password, string hashed)
        => HashPassword(password) == hashed;
}



}