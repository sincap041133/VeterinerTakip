using VeterinerTakip.Api.Dtos;
using VeterinerTakip.Api.Entities;
using VeterinerTakip.Api.Repositories;

namespace VeterinerTakip.Api.Services
{
    public class MuayeneKaydiService : IMuayeneKaydiService
    {
        private static readonly string[] GecerliDurumlar = ["Acik", "Beklemede", "Muayenede", "Tedavide", "Kapandi"];
        private readonly IMuayeneKaydiRepository _repository;
        private readonly IGenericRepository<MusahedeNotu> _notRepository;

        public MuayeneKaydiService(
            IMuayeneKaydiRepository repository,
            IGenericRepository<MusahedeNotu> notRepository)
        {
            _repository = repository;
            _notRepository = notRepository;
        }

        public async Task<List<MuayeneKaydiDto>> GetAllAsync()
        {
            var kayitlar = await _repository.GetAllWithNotlarAsync();
            return kayitlar.Select(MapToDto).ToList();
        }

        public async Task<PagedResult<MuayeneKaydiDto>> GetPagedAsync(int pageNumber = 1, int pageSize = 10)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

            var kayitlar = (await _repository.GetAllWithNotlarAsync())
                .OrderByDescending(x => x.Id)
                .ToList();

            var totalCount = kayitlar.Count;
            var items = kayitlar
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(MapToDto)
                .ToList();

            return new PagedResult<MuayeneKaydiDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<MuayeneKaydiDto?> GetByIdAsync(int id)
        {
            var kayit = await _repository.GetByIdWithNotlarAsync(id);
            return kayit is null ? null : MapToDto(kayit);
        }

        public async Task<MuayeneKaydiDto> CreateAsync(MuayeneKaydiDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.HayvanAdi) || string.IsNullOrWhiteSpace(dto.Tur))
                throw new ArgumentException("Hayvan adı ve tür zorunludur.");

            var entity = new MuayeneKaydi
            {
                HayvanAdi = dto.HayvanAdi.Trim(),
                Tur = dto.Tur.Trim(),
                Durum = string.IsNullOrWhiteSpace(dto.Durum) ? "Acik" : dto.Durum.Trim(),
                UserId = dto.UserId
            };

            await _repository.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task UpdateDurumAsync(int id, string yeniDurum)
        {
            if (!GecerliDurumlar.Contains(yeniDurum))
                throw new ArgumentException("Geçersiz durum değeri.");

            var kayit = await _repository.GetByIdWithNotlarAsync(id)
                ?? throw new ArgumentException("Muayene kaydı bulunamadı.");

            if (string.Equals(kayit.Durum, "Kapandi", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Kapandi durumundaki kaydın durumu değiştirilemez.");

            kayit.Durum = yeniDurum;
            await _repository.UpdateAsync(kayit);
        }

        public async Task AddNotAsync(int muayeneId, int yazarId, string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Not metni boş olamaz.");

            var kayit = await _repository.GetByIdWithNotlarAsync(muayeneId)
                ?? throw new ArgumentException("Muayene kaydı bulunamadı.");

            if (string.Equals(kayit.Durum, "Kapandi", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Kapandi durumundaki kayda yeni not eklenemez.");

            var not = new MusahedeNotu
            {
                MuayeneKaydiId = muayeneId,
                Metin = metin.Trim()
            };

            await _notRepository.AddAsync(not);
        }

        private static MuayeneKaydiDto MapToDto(MuayeneKaydi item) => new()
        {
            Id = item.Id,
            HayvanAdi = item.HayvanAdi,
            Tur = item.Tur,
            Durum = item.Durum,
            UserId = item.UserId
        };
    }
}