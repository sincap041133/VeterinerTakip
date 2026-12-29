using VeterinerTakip.Api.Dtos;
using VeterinerTakip.Api.Repositories;

namespace VeterinerTakip.Api.Services;

public interface IMuayeneKaydiService
{
    Task<PagedResult<MuayeneKaydiDto>> GetPagedAsync(int pageNumber = 1, int pageSize = 10);
    Task UpdateDurumAsync(int id, string yeniDurum);
    Task AddNotAsync(int muayeneId, int yazarId, string metin);
    Task<List<MuayeneKaydiDto>> GetAllAsync();
    Task<MuayeneKaydiDto?> GetByIdAsync(int id);
    Task<MuayeneKaydiDto> CreateAsync(MuayeneKaydiDto dto);
}