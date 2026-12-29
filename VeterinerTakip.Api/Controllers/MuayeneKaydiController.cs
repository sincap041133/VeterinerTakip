using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using VeterinerTakip.Api.Dtos;
using VeterinerTakip.Api.Entities;
using VeterinerTakip.Api.Hubs;
using VeterinerTakip.Api.Services;

namespace VeterinerTakip.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MuayeneKayitlariController : ControllerBase
{
    private readonly IMuayeneKaydiService _service;
    private readonly IHubContext<MuayeneHub> _hubContext;

    public MuayeneKayitlariController(
        IMuayeneKaydiService service,
        IHubContext<MuayeneHub> hubContext)
    {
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
    public async Task<IActionResult> Get(int pageNumber = 1, int pageSize = 10)
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var result = await _service.GetPagedAsync(pageNumber, pageSize);
        if (!IsStaff)
        {
            result.Items = result.Items.Where(x => x.UserId == currentUserId).ToList();
            result.TotalCount = result.Items.Count;
        }

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var kayit = await _service.GetByIdAsync(id);
        if (kayit is null) return NotFound();
        if (!IsStaff && kayit.UserId != currentUserId) return Forbid();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Post(
        MuayeneKaydiDto dto,
        [FromServices] IValidator<MuayeneKaydi> validator)
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var entityForValidation = new MuayeneKaydi
        {
            HayvanAdi = dto.HayvanAdi,
            Tur = dto.Tur,
            Durum = string.IsNullOrWhiteSpace(dto.Durum) ? "Acik" : dto.Durum.Trim(),
            UserId = currentUserId
        };

        var validationResult = await validator.ValidateAsync(entityForValidation);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new
            {
                e.PropertyName,
                e.ErrorMessage
            }));
        }

        dto.UserId = currentUserId;
        var created = await _service.CreateAsync(dto);

        await _hubContext.Clients
            .Group($"muayene-{created.Id}")
            .SendAsync("MuayeneGuncellendi", new
            {
                created.Id,
                created.HayvanAdi,
                created.Tur,
                created.Durum
            });

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/durum")]
    [HttpPut("{id:int}/durum")]
    public async Task<IActionResult> UpdateDurum(int id, [FromBody] DurumGuncelleRequest request)
    {
        if (!TryGetCurrentUserId(out var currentUserId))
            return Unauthorized();

        var kayit = await _service.GetByIdAsync(id);
        if (kayit is null) return NotFound();
        if (!IsStaff && kayit.UserId != currentUserId) return Forbid();

        await _service.UpdateDurumAsync(id, request.YeniDurum);

        await _hubContext.Clients
            .Group($"muayene-{id}")
            .SendAsync("DurumGuncellendi", new
            {
                id,
                yeniDurum = request.YeniDurum
            });

        return NoContent();
    }

    public sealed record DurumGuncelleRequest(string YeniDurum);
}