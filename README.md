# Akıllı Klinik & Randevu / Reçete Asistanı

**.NET 10.0 Windows Forms (C#)** ile geliştirilen **Akıllı Klinik & Randevu / Reçete Asistanı**, kliniklerde hasta takibi, çakışma kontrollü randevu yönetimi, alerji uyarılı muayene/reçete oluşturma, işlem denetim izi (audit log), raporlama veri katmanı ve yapay zeka destekli klinik karar desteği sunan masaüstü uygulamasıdır.

---

## Proje Amacı

- Hasta, doktor, randevu, muayene, reçete ve kullanıcı süreçlerini tek bir merkezi masaüstü uygulamasında yönetmek.
- Rol tabanlı yetkilendirme (**Admin**, **Sekreter**, **Doktor**) ve **SHA-256 + random salt** şifre güvenliği sağlamak.
- Aynı doktor için 30 dakikalık zaman dilimi çakışmalarını engellemek ve en yakın boş saatleri önermek.
- Reçete yazımı sırasında hastanın kayıtlı alerjilerini ilaç etken maddeleriyle karşılaştırarak hekimi uyarmak.
- Kritik işlemlerde (`Giriş`, `Hasta Silme`, `Randevu İptali`, `Reçete Oluşturma`, `Kullanıcı Oluşturma/Silme`) otomatik denetim izi (**Audit Log**) tutmak.
- Yerel (**Ollama**) veya bulut (**Google Gemini**) yapay zeka modelleri üzerinden poliklinik/ön tanı önerisi, ilaç-alerji analizi, hasta geçmişi özeti, hasta bilgilendirme notu ve doğal dille randevu filtreleme desteği sunmak.

---

## Katmanlı Mimari Yapısı

Proje, 21 Aralık'taki **DevExpress WinForms / XtraReport** geçişine hazır olacak şekilde iş mantığını tamamen servis katmanında toplayan temiz bir mimariyle tasarlanmıştır:

```text
AkilliKlinik/
├── Entities/       # Veritabanı varlık sınıfları ve enum tanımları (Kisi, Hasta, Doktor, Kullanici, Randevu, Muayene, Ilac, Recete, ReceteDetay, IslemLog)
├── Interfaces/     # Sözleşmeler (IRepository<T>, IKlinikAiService, IRaporVeriService)
├── Data/           # Entity Framework Core AppDbContext, Seed Data ve generic Repository<T>
├── Services/       # İş mantığı servisleri (AuthService, PasswordHelper, KullaniciService, HastaService, DoktorService, RandevuService, MuayeneReceteService, AuditLogService, RaporVeriService, KlinikAiService)
├── Forms/          # Servis odaklı Windows Forms ekranları (FrmLogin, FrmKayitOl, FrmAnaEkran, FrmDashboard, FrmHastalar, FrmRandevular, FrmMuayeneRecete, FrmKullanicilar)
├── Reports/        # DevExpress XtraReport veri kaynakları için hazır DTO modelleri (RaporDtos.cs)
├── Migrations/     # Entity Framework Core veritabanı migration dosyaları (InitialCreate, AddIslemLoglar)
├── appsettings.example.json
└── Program.cs
```

---

## Kullanılan Teknolojiler

- **Platform & Dil:** .NET 10.0 (`net10.0-windows`), C#, Windows Forms
- **ORM & Veri Erişimi:** Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`)
- **Veritabanı:** Microsoft SQL Server (`.\SQLEXPRESS` / Yerel SQL Server)
- **Güvenlik:** `SHA-256` + 16 byte rastgele salt (`PasswordHelper`), sabit zamanlı doğrulama (`CryptographicOperations.FixedTimeEquals`)
- **Yapılandırma:** `Microsoft.Extensions.Configuration.Json`
- **Yapay Zeka Entegrasyonu:** Yerel **Ollama** (`phi3.5`) veya **Google Gemini API** (`gemini-2.5-flash`)
- **Arayüz & Raporlama (Planlanan):** **DevExpress WinForms & XtraReport** (21 Aralık'ta `Forms/` ekranları DevExpress kontrollerine, `Reports/` katmanı ise `IRaporVeriService` veri sağlayıcısı üzerinden XtraReport şablonlarına bağlanacaktır)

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

### Yapay Zeka Sağlayıcı Seçenekleri

- **Ollama (Varsayılan):** `Provider` değerini `"Ollama"` olarak bırakın. Yerel makinede Ollama servisinin çalışır durumda ve `phi3.5` modelinin yüklü olması gerekir (`ollama pull phi3.5`).
- **Google Gemini:** `Provider` değerini `"Gemini"` yapın ve `GeminiApiKey` alanına geçerli API anahtarınızı yazın.
- Servis kapalıysa veya API anahtarı tanımlı değilse uygulama çökmeden kullanıcıya anlaşılır Türkçe durum mesajı gösterir.

---

## Başlangıç (Seed) Kullanıcı Bilgileri

Veritabanı ilk oluşturulduğunda 3 doktor (**Kardiyoloji**, **Dahiliye**, **Nöroloji**), 3 alerjili hasta (**Penisilin**, **Aspirin**, **İbuprofen/Polen**), 5 ilaç ve aşağıdaki kullanıcılar otomatik olarak eklenir:

| Rol | Kullanıcı Adı | Şifre | Erişebildiği Modüller |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `1234` | Dashboard, Hasta Yönetimi, Randevu İşlemleri, Muayene & Reçete, Kullanıcı Yönetimi |
| **Sekreter** | `sekreter` | `1234` | Dashboard, Hasta Yönetimi, Randevu İşlemleri |
| **Doktor** | `doktor` | `1234` | Dashboard, Randevu İşlemleri, Muayene & Reçete |

> İlk giriş sonrasında seed kullanıcıların şifreleri `PasswordHelper` aracılığıyla otomatik olarak salted `SHA-256` hash formatına yükseltilir.

---

## Test Senaryoları

### 1. Rol Tabanlı Yetkilendirme (Admin / Sekreter / Doktor)
1. **`admin` / `1234`** ile giriş yapın -> Sol menüde tüm modüllerin (**Dashboard**, **Hasta Yönetimi**, **Randevu İşlemleri**, **Muayene & Reçete**, **Kullanıcı Yönetimi**) göründüğünü doğrulayın.
2. **Oturumu Kapat** ile çıkış yapıp **`sekreter` / `1234`** ile giriş yapın -> **Muayene & Reçete** ve **Kullanıcı Yönetimi** butonlarının gizlendiğini doğrulayın.
3. **`doktor` / `1234`** ile giriş yapın -> **Hasta Yönetimi** ve **Kullanıcı Yönetimi** butonlarının gizlendiğini, randevu ekranında yalnızca bağlı doktorun randevularının filtrelendiğini doğrulayın.
4. Giriş ekranındaki **Kayıt Ol** butonuyla yeni bir `Sekreter` veya `Doktor` hesabı oluşturup yeni hesapla giriş yapabildiğinizi test edin.

### 2. Çakışan Randevu ve En Yakın Boş Saat Önerisi
1. `admin` veya `sekreter` ile **Randevu İşlemleri** ekranını açın.
2. **Prof. Dr. Ahmet Yılmaz** için bugünün tarihinde **10:00** saatine bir randevu oluşturun -> Kaydın başarıyla eklendiğini doğrulayın.
3. Aynı doktor ve aynı tarih için tekrar **10:00** saatine yeni bir randevu oluşturmayı deneyin -> Sistemin çakışmayı engellediğini ve o gün için **en yakın boş 30 dakikalık saat dilimlerini** (ör. `09:30, 10:30, 09:00...`) önerdiğini doğrulayın.

### 3. İlaç - Alerji Uyarısı ve Reçete Kaydı
1. **Zeynep Arslan** (kayıtlı alerji: **Penisilin**) için bir randevu oluşturun.
2. `doktor` veya `admin` ile **Muayene & Reçete** ekranına geçip ilgili randevuyu seçin -> Üst kısımda kırmızı **ALERJİ UYARISI: Penisilin** bilgisini doğrulayın.
3. Reçete bölümünden **Augmentin 1000 mg (Amoksisilin (Penisilin))** ilacını seçip **İlaç Ekle (Alerji Kontrolü)** butonuna basın -> Sistemin alerji çakışmasını yakalayıp onay uyarısı gösterdiğini doğrulayın.
4. Güvenli bir ilaç (ör. **Parol 500 mg**) ekleyip teşhis yazın ve **Muayene ve Reçeteyi Kaydet** butonuna basın -> Benzersiz `RCT-YYYYMMDD-XXXXXX` formatında `ReceteKodu` üretildiğini ve randevunun `Tamamlandi` durumuna geçtiğini doğrulayın.

### 4. Yapay Zeka Asistanı (Ollama / Gemini)
1. **Randevu İşlemleri** ekranında şikayet alanına örnek bir şikayet (ör. `"Göğüs sıkışması ve nefes darlığı"`) yazıp **AI Poliklinik / Ön Tanı** butonuna tıklayın.
2. **Muayene & Reçete** ekranında ilaç seçili durumdayken **AI İlaç & Alerji Analizi** ve **AI Hasta Geçmişi** butonlarını test edin.
3. Ollama kapalıyken veya `GeminiApiKey` boşken uygulamanın hata verip kapanmadığını, anlaşılır Türkçe uyarı mesajı döndürdüğünü doğrulayın.
