# Öğrenci İşleri Otomasyonu

C# Windows Forms ve PostgreSQL kullanılarak geliştirilmiş masaüstü otomasyon projesi.

## Özellikler
- Kullanıcı girişi (`kullanicilar`)
- Bölüm ve ders yönetimi (`bolumler`, `dersler`)
- Öğrenci kayıt, listeleme ve fotoğraf (`bytea`) desteği (`ogrenciler`)
- Ders kaydı ve not girişi (`kayitlar`)

## Kurulum
1. Repoyu klonlayın veya indirin.
2. PostgreSQL üzerinde yeni bir veritabanı oluşturun.
3. `veritabani_guncel.sql` dosyasını pgAdmin Query Tool ile çalıştırın.
4. Bağlantı dizesini (`ConnectionString`) kendi PostgreSQL bilgilerinize göre güncelleyin.
5. `OgrencilsleriOtomasyonu.slnx` dosyasını Visual Studio ile açıp derleyin ve çalıştırın.