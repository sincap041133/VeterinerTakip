using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakip.Api.Data;

namespace VeterinerTakip.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Veteriner")]
public class UsersController(VeterinerDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await db.Users
            .Include(u => u.Role)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role != null ? u.Role.Name : null
            })
            .ToListAsync());
}