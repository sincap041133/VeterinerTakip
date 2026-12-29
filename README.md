# VeterinerTakip

## 1. Entity (Varlıklar ve İlişki)
- Ana kayıt (1): MuayeneKaydi (hasta adı, durum bilgisi, oluşturulma tarihi ve sahip kullanıcı).
- Alt kayıtlar (N): MusahedeNotu (muayeneKaydiId, icerik, olusturulmaTarihi) - 1-N ilişki ile MuayeneKaydi altında tutulur.

## 2. Role (Roller ve Veri Sahipliği)
- Roller: Standart kullanıcı ve yetkili/veteriner rolü.
- Sahiplik: Standart kullanıcı yalnız kendi kayıtlarına erişir; yetkili rol tüm kayıtları listeleyip durum güncelleyebilir.

## 3. State (Durum Akışı)
- Akış: Beklemede -> Muayenede -> Taburcu -> Kapandi.
- Engellenen geçişler: Kapandi durumundaki kayda geri dönüş veya yeni not eklenmesi engellenir.

## 4. Validation ve Business Rules
- Girdi doğrulama: E-posta/şifre formatı, hasta adı uzunluğu, izin verilen durum değerleri.
- İş kuralı: Kapanmış kayda müşahede notu eklendiğinde 400 BadRequest döndürülür.

## 5. Event (Canlı Olaylar / SignalR)
- Olaylar: MuayeneGuncellendi, DurumGuncellendi, NotEklendi.
- Oda mantığı: İstemci seçili kayıt için muayene-{id} grubuna katılır; kayıt değiştiğinde önceki gruptan ayrılır.

## Çalıştırma (Docker Compose)
docker compose up --build

- API / Scalar: http://localhost:5000/scalar
- React Web: http://localhost:8081
