# Akıllı Klinik & Randevu / Reçete Asistanı

**.NET 10.0 Windows Forms (C#)** ve **DevExpress WinForms / XtraReport (26.1)** ile geliştirilen **Akıllı Klinik & Randevu / Reçete Asistanı**, kliniklerde hasta/doktor/ilaç yönetimi, çakışma kontrollü randevu planlama, alerji uyarılı muayene ve QR kodlu e-reçete oluşturma, işlem denetim izi (audit log), grafiksel klinik istatistikler ve yapay zeka destekli klinik karar desteği sunan masaüstü uygulamasıdır.

---

## Proje Amacı

- Hasta, doktor, ilaç kataloğu, randevu, muayene, e-reçete ve kullanıcı süreçlerini tek bir modern **DevExpress Ribbon** masaüstü uygulamasında yönetmek.
- Rol tabanlı yetkilendirme (**Admin**, **Sekreter**, **Doktor**), Admin onaylı hesap oluşturma, brute-force giriş kilidi ve **PBKDF2-SHA256 (100.000 iterasyon) + random salt** şifre güvenliği sağlamak.
- Aynı doktor veya aynı hasta için 30 dakikalık zaman dilimi çakışmalarını `Serializable` transaction altında engellemek, geçmiş tarih/mesai dışı kayıtları reddetmek ve en yakın boş saatleri otomatik önermek.
- Reçete yazımı sırasında hastanın kayıtlı alerjilerini Türkçe normalizasyon ve farmakolojik ilaç sınıfı çapraz reaksiyon sözlüğüyle hem ekleme anında hem de kayıt öncesinde karşılaştırarak hekimi uyarmak.
- Kritik işlemlerde (`Giriş/Çıkış`, `Başarısız Giriş`, `Hasta/Doktor/İlaç/Kullanıcı CRUD`, `Randevu Oluşturma/İptali`, `Muayene/Reçete Oluşturma`) otomatik denetim izi (**Audit Log**) tutmak.
- **DevExpress XtraReport (`ReceteReport`)** ile **QR kodlu (`XRBarCode`)** e-reçete önizleme ve tek tıkla **PDF** çıktısı üretmek; tüm listeleri **Excel (`.xlsx`) / PDF** formatında dışa aktarmak.
- Yerel (**Ollama**) veya bulut (**Google Gemini**) yapay zeka modelleri üzerinden poliklinik/ön tanı önerisi, ilaç-alerji analizi, hasta geçmişi özeti, hasta bilgilendirme notu ve doğal dille randevu filtreleme desteği sunmak.

---

## Katmanlı Mimari Yapısı

Proje, iş mantığını tamamen servis katmanında toplayan ve DevExpress arayüz/raporlama bileşenleriyle gevşek bağlı konuşan katmanlı bir mimariyle tasarlanmıştır:

```text
AkilliKlinik/
├── Entities/             # Veritabanı varlık sınıfları ve enum tanımları (Kisi, Hasta, Doktor, Kullanici, Randevu, Muayene, Ilac, Recete, ReceteDetay, IslemLog)
├── Interfaces/           # Sözleşmeler (IRepository<T>, IKlinikAiService, IRaporVeriService)
├── Data/                 # Entity Framework Core AppDbContext, Seed Data ve generic Repository<T>
├── Services/             # İş mantığı servisleri (AuthService, PasswordHelper, KullaniciService, HastaService, DoktorService, IlacService, RandevuService, MuayeneReceteService, AuditLogService, RaporVeriService, KlinikAiService)
├── Forms/                # DevExpress XtraForm ekranları (FrmLogin, FrmKayitOl, FrmDashboard, FrmHastalar, FrmDoktorlar, FrmIlaclar, FrmRandevular, FrmMuayeneRecete, FrmKullanicilar, FrmIslemLoglari)
├── Reports/              # DevExpress XtraReport QR kodlu E-Reçete tasarımı (ReceteReport.cs) ve DTO modelleri (RaporDtos.cs)
├── Migrations/           # Entity Framework Core veritabanı migration dosyaları (InitialCreate, AddIslemLoglar, AddDemoSeedData)
├── DXWinRibbonForm1.cs   # Ana DevExpress RibbonForm kabuk ekranı ve rol bazlı modül yönlendirmesi
├── RibbonUiHelper.cs     # Dinamik Ribbon ikon üretimi ve boş grup gizleme yardımcısı
├── GridUiHelper.cs       # DevExpress GridView Türkçe başlık, durum renklendirme ve Excel/PDF dışa aktarım yardımcısı
├── KlinikLocalization.cs # DevExpress GridControl ve Editors bileşenleri için Türkçe yerelleştirme
├── appsettings.example.json
└── Program.cs
```

---

## Kullanılan Teknolojiler

- **Platform & Dil:** .NET 10.0 (`net10.0-windows`), C#, Windows Forms
- **Arayüz & Raporlama:** **DevExpress WinForms 26.1** (`RibbonForm`, `XtraForm`, `GridControl`, `ChartControl`, `XtraTabControl`, `LookUpEdit`, `WXI` Skin) & **DevExpress XtraReport** (`ReceteReport`, `XRBarCode` QR Kod, PDF/XLSX Export)
- **ORM & Veri Erişimi:** Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`)
- **Veritabanı:** Microsoft SQL Server (`.\SQLEXPRESS` / Yerel SQL Server)
- **Güvenlik:** `PBKDF2-SHA256` (100.000 iterasyon) + 16 byte rastgele salt (`PasswordHelper`), sabit zamanlı doğrulama (`CryptographicOperations.FixedTimeEquals`), 5 hatalı denemede geçici hesap kilidi ve AI isteklerinde KVKK hasta kimlik maskelemesi
- **Yapılandırma:** `Microsoft.Extensions.Configuration.Json`
- **Yapay Zeka Entegrasyonu:** Yerel **Ollama** (`phi3.5`) veya **Google Gemini API** (`gemini-2.5-flash`)

---

## Kurulum ve Yapılandırma (`appsettings.example.json`)

Güvenlik amacıyla `appsettings.json` dosyası `.gitignore` içinde hariç tutulmuştur. Projeyi ilk kez çalıştırmadan önce aşağıdaki adımları izleyin:

1. `AkilliKlinik/appsettings.example.json` dosyasını aynı klasörde **`appsettings.json`** adıyla kopyalayın.
2. SQL Server bağlantı dizesini ve Yapay Zeka sağlayıcı ayarlarını kendi ortamınıza göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=AkilliKlinikDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AiSettings": {
    "Provider": "Ollama",
    "OllamaUrl": "http://localhost:11434/api/generate",
    "OllamaModel": "phi3.5",
    "GeminiApiKey": "",
    "GeminiModel": "gemini-2.5-flash"
  }
}
```

3. SQL Server (`SQLEXPRESS` veya yerel SQL Server instance) servisinin çalıştığından emin olun.
4. `dotnet-ef` aracı kurulu değilse yükleyin:
   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.16
   ```
5. Tüm migration'ları veritabanına uygulayın:
   ```powershell
   dotnet ef database update --project AkilliKlinik/AkilliKlinik.csproj --startup-project AkilliKlinik/AkilliKlinik.csproj
   ```
6. Projeyi derleyin ve çalıştırın:
   ```powershell
   dotnet build AkilliKlinik/AkilliKlinik.csproj
   dotnet run --project AkilliKlinik/AkilliKlinik.csproj
   ```

---

## Başlangıç (Seed) Kullanıcı Bilgileri ve Rol Yetkileri

Veritabanı ilk oluşturulduğunda 3 doktor (**Kardiyoloji**, **Dahiliye**, **Nöroloji**), 3 alerjili hasta (**Penisilin**, **Aspirin**, **İbuprofen/Polen**), 5 ilaç, örnek randevular, tamamlanmış bir örnek muayene/e-reçete (`RCT-20261220-DEMO01`) ve aşağıdaki kullanıcılar otomatik olarak eklenir:

| Rol | Kullanıcı Adı | Şifre | Erişebildiği Modüller |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `1234` | Dashboard & Grafikler, Hasta Yönetimi, Doktor Yönetimi (Tam Yetki), Randevu İşlemleri, Muayene & Reçete, İlaç Tanımları, Kullanıcı Yönetimi, İşlem Logları, Örnek Reçete (QR) |
| **Sekreter** | `sekreter` | `1234` | Dashboard & Grafikler, Hasta Yönetimi, Doktor Yönetimi (Salt Okunur), Randevu İşlemleri |
| **Doktor** | `doktor` | `1234` | Dashboard & Grafikler, Randevu İşlemleri (Kendi Randevuları), Muayene & Reçete, İlaç Tanımları, Örnek Reçete (QR) |

> İlk giriş sonrasında seed kullanıcıların şifreleri `PasswordHelper` aracılığıyla otomatik olarak `PBKDF2-SHA256` hash formatına yükseltilir ve durum çubuğunda varsayılan şifre uyarısı gösterilir.

---

## Test Senaryoları

### 1. Rol Tabanlı Yetkilendirme (Admin / Sekreter / Doktor)
1. **`admin` / `1234`** ile giriş yapın -> Üst DevExpress Ribbon menüsünde tüm klinik, yönetim ve raporlama modüllerinin aktif olduğunu doğrulayın.
2. **Oturumu Kapat** ile çıkış yapıp **`sekreter` / `1234`** ile giriş yapın -> **Muayene & Reçete**, **İlaç Tanımları**, **Kullanıcı Yönetimi** ve **İşlem Logları** butonlarının gizlendiğini; **Doktor Yönetimi** ekranında yalnızca görüntüleme yapılabildiğini doğrulayın.
3. **`doktor` / `1234`** ile giriş yapın -> Randevu ve Muayene ekranlarında yalnızca bağlı doktorun kendi randevularının ve reçetelerinin listelendiğini doğrulayın.

### 2. Çakışan Randevu ve En Yakın Boş Saat Önerisi
1. `admin` veya `sekreter` ile **Randevu İşlemleri** ekranını açın.
2. **Prof. Dr. Ahmet Yılmaz** için seçili tarihte **10:00** saatine bir randevu oluşturun.
3. Aynı doktor ve aynı tarih için tekrar **10:00** saatine yeni bir randevu oluşturmayı deneyin -> Sistemin çakışmayı engellediğini, en yakın boş 30 dakikalık saat dilimlerini önerdiğini ve saat kutusunu otomatik olarak en yakın boş saate güncellediğini doğrulayın.

### 3. İlaç - Alerji Uyarısı, QR Kodlu E-Reçete ve PDF Çıktısı
1. `doktor` veya `admin` ile **Muayene & Reçete** ekranına geçip **Zeynep Arslan** (kayıtlı alerji: **Penisilin**) randevusunu seçin -> Üst kısımda kırmızı **ALERJİ UYARISI: Penisilin** bilgisini doğrulayın.
2. **Augmentin 1000 mg (Amoksisilin (Penisilin))** ilacını seçip **İlaç Ekle (Alerji Kontrolü)** butonuna basın -> Sistemin alerji çakışmasını yakalayıp onay uyarısı gösterdiğini doğrulayın.
3. Güvenli bir ilaç (ör. **Parol 500 mg**) ekleyip teşhis yazın ve **Muayene & Reçete Kaydet** butonuna basın -> `RCT-YYYYMMDD-XXXXXX` formatında `ReceteKodu` üretildiğini, **Son Reçete Önizle (QR)** ile DevExpress `XtraReport` üzerinde QR kodlu e-reçetenin açıldığını ve **Geçmiş Reçeteler & E-Reçete Arşivi** sekmesinden istediğiniz zaman PDF olarak indirilebildiğini doğrulayın.

### 4. Yapay Zeka Asistanı (5 Karar Destek Özelliği)
1. **Randevu İşlemleri:** Şikayet yazıp **AI Poliklinik / Ön Tanı** önerisi alın; üstteki arama kutusuna `"Bugün Kardiyoloji bekleyen randevular"` yazıp **AI ile Filtrele** butonunu test edin.
2. **Hasta Yönetimi:** Bir hasta seçip **AI Hasta Geçmişi Özeti Al** butonunu test edin.
3. **Muayene & Reçete:** Reçete hazırlarken **AI İlaç & Alerji Analizi**, **AI Hasta Geçmişi** ve **AI Hasta Bilgilendirme** butonlarını test edin.
