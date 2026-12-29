using VeterinerTakip.Api.Repositories;

namespace VeterinerTakip.Api.Dtos;

public record MuayeneDetayDto(
    int Id,
    string HayvanAdi,
    string Tur,
    string Durum,
    DateTime Tarih,
    int UserId,
    List<MusahedeNotuDto> Notlar
);

public record MuayeneOlusturDto(string HayvanAdi, string Tur, int UserId);

public record NotEkleDto(string Metin);

public record DurumGuncelleDto(string YeniDurum);

public record MuayeneSayfaYaniti(PagedResult<MuayeneDetayDto> Sayfa);