using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakip.Api.Data;
using VeterinerTakip.Api.Entities;
using VeterinerTakip.Api.Services;

namespace VeterinerTakip.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(VeterinerDbContext db, TokenService tokenService) : ControllerBase
{
    public record RegisterDto(string? FullName, string Email, string Password);
    public record LoginDto(string Email, string Password);

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email))
            return BadRequest("Bu e-posta zaten kayıtlı.");

        var role = await db.Roles.FirstOrDefaultAsync(x => x.Name == "HastaSahibi");
        if (role is null)
        {
            role = new Role { Name = "HastaSahibi" };
            db.Roles.Add(role);
            await db.SaveChangesAsync();
        }

        var user = new User
        {
            FullName = string.IsNullOrWhiteSpace(dto.FullName) ? "Veteriner Kullanıcı" : dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RoleId = role.Id
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Ok(new { user.Id, user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await db.Users.Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Email == email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("E-posta veya şifre hatalı.");

        var roleName = user.Role?.Name ?? "HastaSahibi";
        var token = tokenService.CreateToken(user, roleName);

        return Ok(new { token, user.Id, role = roleName });
    }
}