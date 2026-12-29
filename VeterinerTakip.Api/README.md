# VeterinerTakip.Api

## 1. Entity (Varlıklar ve İlişki)
- **Ana Kayıt (1):** `MuayeneKaydi` (klinik muayene kaydı). Özgün alanlar: `Id`, `HayvanAdi`, `Tur`, `Durum`, `Tarih`, `SahipKullaniciId`, `VeterinerId`.
- **Alt Kayıtlar (N):** `MusahedeNotu` (zamanla eklenen gözlem/tedavi notları). Özgün alanlar: `Id`, `MuayeneKaydiId`, `YazarId`, `Metin`, `OlusturulmaTarihi`.
- **İlişki:** `MuayeneKaydi` (1) — `MusahedeNotu` (N) (`Include` ile yüklenir); `User` ile `Role` ilişkisi.

## 2. Role (Roller ve Veri Sahipliği)
- **Roller:** `Kullanici` (hasta sahibi / standart) ve `Veteriner` (yetkili).
- **Sahiplik:** Standart kullanıcı yalnız kendi `MuayeneKaydi` kayıtlarını ve alt notlarını görür (`ClaimTypes.NameIdentifier` kontrolü).
- **Yetkili Rol:** `Veteriner` tüm kayıtları listeleyebilir, durum güncelleyebilir ve not ekleyebilir.

## 3. State (Durum Akışı)
- **Durumlar:** `Beklemede` → `Muayenede` → `Tedavide` → `Kapandi`.
- **Engellenen Geçişler:** `Kapandi` durumundaki kayda geri dönüş veya yeni `MusahedeNotu` eklenmesi engellenir.

## 4. Validation ve Business Rules
- **FluentValidation (en az 3 kural):**
  1. `HayvanAdi` boş olamaz, en fazla 100 karakter.
  2. `Tur` izin verilen listede olmalı (`Kedi`, `Kopek`, `Kus`, `Diger`).
  3. `MusahedeNotu.Metin` en az 5, en fazla 1000 karakter.
- **İş Kuralı (400 BadRequest):** `Kapandi` durumundaki muayene kaydına yeni gözlem notu eklenemez.

## 5. Event (Canlı Olaylar / SignalR)
- **Olaylar:** Yeni `MusahedeNotu` eklendiğinde veya `Durum` değiştiğinde ilgili odaya canlı bildirim gönderilir.
- **Oda Mantığı:** İstemciler `muayene-{id}` grubuna katılır; o kaydı görüntüleyen kullanıcılar sayfayı yenilemeden güncellenir.

## Çalıştırma (Docker Compose)
```bash
docker compose up --build
```