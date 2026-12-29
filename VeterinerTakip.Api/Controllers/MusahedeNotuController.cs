using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VeterinerTakip.Api.Data;
using VeterinerTakip.Api.Hubs;
using VeterinerTakip.Api.Services;

namespace VeterinerTakip.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MusahedeNotlariController : ControllerBase
{
    private readonly VeterinerDbContext _db;
    private readonly IMuayeneKaydiService _service;
    private readonly IHubContext<MuayeneHub> _hubContext;

    public MusahedeNotlariController(
        VeterinerDbContext db,
        IMuayeneKaydiService service,
        IHubContext<MuayeneHub> hubContext)
    {
        _db = db;
        _service = service;
        _hubContext = hubContext;
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.TryParse(raw, out userId);
    }

    private bool IsStaff =>
        User.IsInRole("Admin") || User.IsInRole("Veteriner");

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var query = _db.MusahedeNotlari.AsQueryable();
        if (!IsStaff)
            query = query.Where(n => n.MuayeneKaydi != null && n.MuayeneKaydi.UserId == currentUserId);

        return Ok(await query.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] NotEkleRequest request)
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var kayit = await _service.GetByIdAsync(request.MuayeneKaydiId);
        if (kayit is null) return NotFound();
        if (!IsStaff && kayit.UserId != currentUserId) return Forbid();

        await _service.AddNotAsync(request.MuayeneKaydiId, currentUserId, request.Metin);

        await _hubContext.Clients
            .Group($"muayene-{request.MuayeneKaydiId}")
            .SendAsync("NotEklendi", new
            {
                id = 0,
                muayeneKaydiId = request.MuayeneKaydiId,
                metin = request.Metin.Trim(),
                tarih = DateTime.UtcNow,
                yazarId = currentUserId
            });

        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var not = await _db.MusahedeNotlari
            .Include(n => n.MuayeneKaydi)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (not is null) return NotFound();
        if (!IsStaff && not.MuayeneKaydi?.UserId != currentUserId) return Forbid();

        _db.MusahedeNotlari.Remove(not);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    public sealed record NotEkleRequest(int MuayeneKaydiId, string Metin);
}