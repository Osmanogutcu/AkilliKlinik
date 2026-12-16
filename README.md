# Akıllı Klinik & Randevu / Reçete Asistanı

**.NET 10.0 Windows Forms (C#)** ile geliştirilen **Akıllı Klinik & Randevu / Reçete Asistanı**, kliniklerde hasta takibi, çakışma kontrollü randevu yönetimi, alerji uyarılı muayene/reçete oluşturma ve yapay zeka destekli klinik karar desteği sunan masaüstü uygulamasıdır.

---

## Proje Amacı

- Hasta, doktor, randevu, muayene ve reçete süreçlerini tek bir merkezi masaüstü uygulamasında toplamak.
- Rol tabanlı yetkilendirme (**Admin**, **Sekreter**, **Doktor**) ile güvenli ekran erişimi sağlamak.
- Aynı doktor için 30 dakikalık zaman dilimi çakışmalarını engellemek ve en yakın boş saatleri önermek.
- Reçete yazımı sırasında hastanın kayıtlı alerjilerini ilaç etken maddeleriyle karşılaştırarak hekimi uyarmak.
- Yerel (**Ollama**) veya bulut (**Google Gemini**) yapay zeka modelleri üzerinden poliklinik/ön tanı önerisi, ilaç etkileşim analizi ve hasta geçmişi özeti sunmak.

---

## Katmanlı Mimari Yapısı

Proje, sorumlulukların ayrılması (Separation of Concerns) prensibine uygun olarak aşağıdaki klasör yapısıyla tasarlanmıştır:

```text
AkilliKlinik/
├── Entities/       # Veritabanı varlık sınıfları ve enum tanımları (Kisi, Hasta, Doktor, Kullanici, Randevu, Muayene, Ilac, Recete, ReceteDetay)
├── Interfaces/     # Generic repository (IRepository<T>) ve Yapay Zeka servisi (IKlinikAiService) sözleşmeleri
├── Data/           # Entity Framework Core DbContext (AppDbContext), Seed Data ve generic Repository<T> uygulaması
├── Services/       # İş mantığı servisleri (AuthService, HastaService, DoktorService, RandevuService, MuayeneReceteService, KlinikAiService)
├── Forms/          # Windows Forms kullanıcı arayüzleri (FrmLogin, FrmAnaEkran, FrmDashboard, FrmHastalar, FrmRandevular, FrmMuayeneRecete)
├── Reports/        # Raporlama şablonları (DevExpress XtraReport entegrasyonu için ayrılmıştır)
├── Migrations/     # Entity Framework Core veritabanı göç (migration) dosyaları
├── appsettings.example.json
└── Program.cs
```

---

## Kullanılan Teknolojiler

- **Platform & Dil:** .NET 10.0 (`net10.0-windows`), C#, Windows Forms
- **ORM & Veri Erişimi:** Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`)
- **Veritabanı:** Microsoft SQL Server (`SQLEXPRESS` / Yerel SQL Server)
- **Yapılandırma:** `Microsoft.Extensions.Configuration.Json`
- **Yapay Zeka Entegrasyonu:** Yerel **Ollama** (`phi3.5`) veya **Google Gemini API** (`gemini-2.5-flash`)
- **Arayüz Bileşenleri (Planlanan):** **DevExpress WinForms** (21 Aralık'ta mevcut servis odaklı WinForms ekranlarının DevExpress kontrollerine ve `Reports` katmanının DevExpress raporlarına dönüştürülmesi planlanmaktadır)

---

## Yapılandırma (`appsettings.example.json`)

Güvenlik amacıyla `appsettings.json` dosyası `.gitignore` içinde hariç tutulmuştur. Projeyi çalıştırmadan önce:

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

### Yapay Zeka Sağlayıcı Seçenekleri

- **Ollama (Varsayılan):** `Provider` değerini `"Ollama"` olarak bırakın. Yerel makinede Ollama servisinin çalışır durumda ve `phi3.5` modelinin yüklü olması gerekir (`ollama pull phi3.5`).
- **Google Gemini:** `Provider` değerini `"Gemini"` yapın ve `GeminiApiKey` alanına geçerli API anahtarınızı yazın.
- Servis kapalıysa veya API anahtarı tanımlı değilse uygulama çökmeden kullanıcıya açıklayıcı bir durum mesajı gösterir.

---

## Veritabanı Kurulum Adımları

1. SQL Server (`SQLEXPRESS` veya yerel SQL Server instance) servisinin çalıştığından emin olun.
2. `dotnet-ef` aracı kurulu değilse yükleyin:
   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.16
   ```
3. Proje dizininde migration'ları veritabanına uygulayın:
   ```powershell
   dotnet ef database update --project AkilliKlinik/AkilliKlinik.csproj --startup-project AkilliKlinik/AkilliKlinik.csproj
   ```
4. Uygulamayı derleyin ve çalıştırın:
   ```powershell
   dotnet build AkilliKlinik/AkilliKlinik.csproj
   dotnet run --project AkilliKlinik/AkilliKlinik.csproj
   ```

---

## Başlangıç (Seed) Kullanıcı Bilgileri

Veritabanı ilk kez oluşturulduğunda 3 doktor, 3 alerjili hasta, 5 ilaç ve aşağıdaki test kullanıcıları otomatik olarak eklenir:

| Rol | Kullanıcı Adı | Şifre | Erişebildiği Modüller |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `1234` | Dashboard, Hasta Yönetimi, Randevu İşlemleri, Muayene & Reçete |
| **Sekreter** | `sekreter` | `1234` | Dashboard, Hasta Yönetimi, Randevu İşlemleri |
| **Doktor** | `doktor` | `1234` | Dashboard, Randevu İşlemleri, Muayene & Reçete |

