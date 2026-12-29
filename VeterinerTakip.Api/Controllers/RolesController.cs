using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakip.Api.Data;

namespace VeterinerTakip.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Veteriner")]
public class RolesController(VeterinerDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await context.Roles.ToListAsync());
}