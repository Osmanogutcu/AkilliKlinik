# Akıllı Klinik & Randevu / Reçete Asistanı — Proje Teknik Raporu (Taslak)

---

## 1. Kapak Bilgileri ve Proje Özeti

- **Proje Adı:** Akıllı Klinik & Randevu / Reçete Asistanı
- **Platform:** .NET 10.0 Windows Forms (C#) & DevExpress WinForms / XtraReport (26.1) Masaüstü Uygulaması
- **GitHub Deposu:** `https://github.com/Osmanogutcu/AkilliKlinik`
- **Hazırlayan:** *(Öğrenci Adı Soyadı / Numarası — Sunum öncesinde doldurulacaktır)*
- **Ders / Dönem:** *(Ders Adı / 2026-2027 Güz Dönemi)*

### Proje Özeti
**Akıllı Klinik & Randevu / Reçete Asistanı**, poliklinik ve özel kliniklerin hasta/hekim/ilaç kayıt, çakışma kontrollü randevu planlama, alerji uyarılı muayene ve QR kodlu e-reçete oluşturma süreçlerini tek bir masaüstü uygulamasında dijitalleştirmek amacıyla geliştirilmiştir. Uygulama; **DevExpress RibbonForm (`WXI` teması)**, etkileşimli grafikler (`ChartControl`), Türkçe yerelleştirilmiş gelişmiş veri tabloları (`GridControl`), QR kodlu raporlama (`XtraReport` + `XRBarCode`), rol tabanlı erişim kontrolü (`Admin`, `Sekreter`, `Doktor`), `SHA-256 + Random Salt` parola güvenliği, kapsamlı işlem denetim izi (`Audit Log`) ve yerel/bulut Yapay Zeka karar destek modülü (`Ollama` / `Google Gemini`) içerir.

---

## 2. Kullanılan Teknolojiler

| Kategori | Teknoloji / Paket | Kullanım Amacı |
| :--- | :--- | :--- |
| **Çalışma Zamanı ve Dil** | .NET 10.0 (`net10.0-windows`), C# | Masaüstü uygulama geliştirme ve modern C# özellikleri |
| **Arayüz ve Raporlama** | **DevExpress WinForms (`26.1.*`) & `DevExpress.Reporting.Core` (`26.1.*`)** | `RibbonForm`, `XtraForm`, `GridControl`, `ChartControl`, `XtraTabControl`, QR kodlu `XtraReport` ve PDF/XLSX dışa aktarım |
| **ORM & Veri Erişimi** | `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.16`), `Microsoft.EntityFrameworkCore.Tools` (`10.0.16`) | Code-First veritabanı tasarımı, LINQ sorguları, Migration yönetimi |
| **Veritabanı** | Microsoft SQL Server (`.\SQLEXPRESS`, `AkilliKlinikDb`) | İlişkisel veri saklama, indeksleme ve transaction yönetimi |
| **Yapılandırma** | `Microsoft.Extensions.Configuration.Json` (`10.0.16`) | `appsettings.json` üzerinden bağlantı dizesi ve AI ayarlarının okunması |
| **Güvenlik** | `System.Security.Cryptography` (`Rfc2898DeriveBytes.Pbkdf2`, `SHA256`, `RandomNumberGenerator`, `CryptographicOperations.FixedTimeEquals`) | 100.000 iterasyonlu PBKDF2 parola hashleme, giriş deneme kilidi, Admin onaylı hesap oluşturma ve AI promptlarında KVKK kısmi maskeleme |
| **Yapay Zeka Entegrasyonu** | Yerel **Ollama** (`phi3.5`) ve **Google Gemini API** (`gemini-2.5-flash`) — `HttpClient` & `System.Text.Json` | Poliklinik/ön tanı önerisi, ilaç-alerji analizi, geçmiş özeti, hasta bilgilendirme notu ve doğal dil filtreleme |

---

## 3. Veritabanı Mimarisi ve Tablo İlişkileri

Veritabanı **EF Core Code-First** yaklaşımı ile oluşturulmuş ve `InitialCreate`, `AddIslemLoglar`, `AddDemoSeedData` migration adımlarıyla SQL Server üzerinde ayağa kaldırılmıştır.

### Tablolar ve İlişkiler

1. **`Kisiler` (TPH — Table Per Hierarchy):**
   - `Kisi` soyut taban sınıfı ile `Hasta` ve `Doktor` alt sınıfları `Discriminator` kolonu üzerinden tek tabloda tutulur.
   - `TCKimlik` alanı üzerinde **Unique Index** bulunur.
   - `Doktor.MuayeneUcreti` alanı `decimal(18,2)` olarak yapılandırılmıştır.
2. **`Kullanicilar`:**
   - `Id`, `KullaniciAdi` (**Unique Index**), `Sifre` (salted SHA-256), `Rol` (`KullaniciRolu`: `Admin`, `Sekreter`, `Doktor`), `DoktorId` (nullable FK -> `Kisiler`).
   - `Kullanici -> Doktor` ilişkisi `DeleteBehavior.SetNull` olarak ayarlanmıştır.
3. **`Randevular`:**
   - `Id`, `HastaId` (FK), `DoktorId` (FK), `RandevuTarihi`, `Sikayet`, `Durum` (`RandevuDurumu`: `Bekliyor`, `Muayenede`, `Tamamlandi`, `IptalEdildi`).
   - `Randevu -> Hasta` ve `Randevu -> Doktor` ilişkilerinde `DeleteBehavior.Restrict` kullanılarak SQL Server **multiple cascade path** hatası önlenmiştir.
4. **`Muayeneler`:**
   - `Id`, `RandevuId` (1-1 ilişki -> `Randevular`), `TaniKodu`, `Teshis`, `DoktorNotu`, `MuayeneTarihi`.
5. **`Ilaclar`, `Receteler` ve `ReceteDetaylari`:**
   - `Receteler` tablosu `MuayeneId` ile `Muayeneler` tablosuna bağlanır ve `ReceteKodu` üzerinde **Unique Index** taşır.
   - `ReceteDetaylari`, `Receteler` ve `Ilaclar` arasında çoktan-çoğa (N:M) ilişki kurarak `Doz`, `KullanimSekli`, `Adet` ve `SureGun` bilgilerini saklar.
6. **`IslemLoglar`:**
   - `Id`, `KullaniciAdi`, `Rol`, `IslemTuru`, `Detay`, `Tarih` alanlarıyla kritik sistem işlemlerinin denetim izini tutar.

### İlişki Özeti (ER Diyagramı)

```text
Kisi (abstract)
 ├── Hasta (1) ──────< (N) Randevu (N) >────── (1) Doktor
 │                           │                       ▲
 │                           │ (1-1)                 │ (0..1)
 │                           ▼                       │
 │                        Muayene               Kullanici
 │                           │ (1-N)
 │                           ▼
 │                        Recete (1) ──< (N) ReceteDetay (N) >── (1) Ilac
 │
IslemLog (Bağımsız Denetim İzi Tablosu)
```

---

## 4. OOP Prensipleri

Projede Nesne Yönelimli Programlama (OOP) ilkeleri doğrudan alan modelleri ve katmanlar üzerinde uygulanmıştır:

- **Soyutlama (Abstraction):** `Entities/Kisi.cs` soyut (`abstract`) taban sınıf olarak tanımlanmış ve alt sınıfların kendi rol bilgisini üretmesini zorunlu kılan `public abstract string RolBilgisiGetir();` metodunu içermiştir.
- **Kalıtım (Inheritance):** `Hasta : Kisi` ve `Doktor : Kisi` sınıfları ortak kimlik bilgilerini (`Id`, `TCKimlik`, `Ad`, `Soyad`, `Telefon`, `DogumTarihi`, `TamAd`) `Kisi` sınıfından devralır; yalnızca kendilerine özgü alanları (`KanGrubu`, `Alerjiler`, `Unvan`, `Brans`, `MuayeneUcreti` vb.) ekler.
- **Kapsülleme (Encapsulation):** `Kisi.TCKimlik` özelliği özel `_tcKimlik` alanı üzerinden kapsüllenmiş; `set` bloğunda 11 hane ve yalnızca rakam doğrulaması yapılarak geçersiz atamalarda `ArgumentException` fırlatılmıştır. Ek olarak `HastaService.TcKimlikGecerliMi` metodu resmi TC Kimlik Mod 10 algoritmasını uygular.
- **Polimorfizm (Polymorphism):** `Hasta` ve `Doktor` sınıfları `RolBilgisiGetir()` metodunu kendi bağlamlarına göre `override` ederek farklı formatlarda bilgi döndürür; `FrmDashboard` üzerindeki **Klinik Kişi Özeti** butonunda tüm doktor ve hastalar ortak `IEnumerable<Kisi>` koleksiyonunda birleştirilip `k.RolBilgisiGetir()` polimorfik olarak çalıştırılır.
- **Arayüzler (Interfaces):**
  - `IRepository<T>`: Generic veri erişim sözleşmesi (`GetAll`, `GetById`, `Find`, `Add`, `Update`, `Delete`).
  - `IKlinikAiService`: Yapay zeka karar destek yeteneklerinin sözleşmesi.
  - `IRaporVeriService`: DevExpress rapor ve istatistik ekranları için veri sağlayıcı sözleşmesi.
- **Generic Repository Deseni:** `Data/Repository<T>` sınıfı `IRepository<T>` arayüzünü EF Core `DbSet<T>` üzerinde uygulayarak kod tekrarını azaltır.

---

## 5. Katmanlı Mimari ve AI Entegrasyonu

### Katmanlı Mimari
- **Entities:** Domain modelleri ve enum'lar (`RandevuDurumu`, `KullaniciRolu`).
- **Interfaces:** Gevşek bağlılık (loose coupling) sağlayan servis ve repository arayüzleri.
- **Data:** `AppDbContext`, tekil `AppConfiguration`, Fluent API kısıtlamaları, Seed Data ve `Repository<T>`.
- **Services:** Tüm iş kuralları (`AuthService`, `PasswordHelper`, `KullaniciService`, `HastaService`, `DoktorService`, `IlacService`, `RandevuService`, `MuayeneReceteService`, `AuditLogService`, `RaporVeriService`, `KlinikAiService`).
- **Forms & UI Yardımcıları:** Doğrudan `AppDbContext` erişimi olmayan DevExpress `RibbonForm` / `XtraForm` ekranları, Türkçe yerelleştirme (`KlinikLocalization`), dinamik Ribbon ikon üretici (`RibbonUiHelper`) ve tablo biçimlendirme/dışa aktarım yardımcısı (`GridUiHelper`).
- **Reports:** DevExpress `XtraReport` tabanlı QR kodlu e-reçete şablonu (`ReceteReport`) ve veri DTO sınıfları (`ReceteRaporDto`, `BransRandevuIstatistikDto`, `EnSikIlacDto`).

### Yapay Zeka (AI) Entegrasyonu — `KlinikAiService`
`IKlinikAiService` üzerinden 5 temel karar destek yeteneği ekranlara entegre edilmiştir:
1. `PoliklinikVeOnTaniOnerAsync` (`FrmRandevular`): Hasta şikayeti, yaş ve kronik hastalıklara göre poliklinik/ön tanı önerisi.
2. `IlacAlerjiVeEtkilesimAnaliziAsync` (`FrmMuayeneRecete`): Seçilen ilaçlar ile hastanın alerji/kronik hastalık profilinin etkileşim analizi.
3. `HastaGecmisiOzetleAsync` (`FrmHastalar` & `FrmMuayeneRecete`): Hastanın geçmiş muayene kayıtlarından hekim için hızlı klinik özet.
4. `HastaBilgilendirmeNotuUretAsync` (`FrmMuayeneRecete`): Teşhis ve yazılan ilaçları hastanın anlayacağı sade Türkçe talimat notuna dönüştürme.
5. `DogalDilFiltreIsteAsync` (`FrmRandevular`): Doğal Türkçe randevu arama cümlesini (ör. *"Bugün Kardiyoloji bekleyen randevular"*) yapılandırılmış JSON filtresine dönüştürüp tabloya uygulama.

Sağlayıcı seçimi `appsettings.json` içindeki `AiSettings:Provider` anahtarı ile (`Ollama` veya `Gemini`) kod değişikliği olmadan yapılabilir. Servis kapalıysa veya API anahtarı tanımlı değilse `try/catch` yapısı sayesinde uygulama çökmez ve kullanıcıya anlaşılır Türkçe bilgi mesajı verir.

---

## 6. Ekran Akışları (DevExpress WinForms & XtraReport)

1. **Giriş ve Kayıt Ekranı (`FrmLogin` & `FrmKayitOl`):**
   - DevExpress `XtraForm`, `TextEdit`, `LookUpEdit` ve `SimpleButton` bileşenleriyle kullanıcı girişi (`AuthService` + `PasswordHelper`) ve yeni `Sekreter`/`Doktor` hesabı oluşturma.
   - *[Ekran Görüntüsü Yer Tutucusu]*
2. **Ana Ribbon Kabuk Ekranı (`DXWinRibbonForm1`):**
   - DevExpress `RibbonControl` ve `RibbonStatusBar` üzerinde rol tabanlı modül görünürlüğü (`Admin`, `Sekreter`, `Doktor`), `RibbonUiHelper` ile otomatik ikon/grup düzeni ve oturum kapatma.
   - *[Ekran Görüntüsü Yer Tutucusu]*
3. **Klinik Özet Paneli & Grafikler (`FrmDashboard`):**
   - 4 adet renkli KPI özet kartı, `ChartControl` ile **Branş Bazlı Randevu Sayıları** ve **En Sık Yazılan İlaçlar** sütun grafikleri, alt kısımda `GridControl` günlük randevu listesi.
   - *[Ekran Görüntüsü Yer Tutucusu]*
4. **Hasta, Doktor ve İlaç Yönetimi (`FrmHastalar`, `FrmDoktorlar`, `FrmIlaclar`):**
   - TC Kimlik Mod 10 doğrulamalı hasta ve hekim yönetimi, barkod/etken madde bazlı ilaç kataloğu yönetimi, AI hasta geçmişi özeti ve tek tıkla Excel/PDF tablo dışa aktarımı.
   - *[Ekran Görüntüsü Yer Tutucusu]*
5. **Randevu İşlemleri (`FrmRandevular`):**
   - Doktor/durum/tarih filtreleme, **AI Doğal Dil Filtreleme**, doktor ve hasta bazlı 30 dakikalık çakışma engeli + en yakın boş saatin otomatik seçilmesi, durum renklendirmeli `GridControl` ve AI poliklinik önerisi.
   - *[Ekran Görüntüsü Yer Tutucusu]*
6. **Muayene & Reçete + E-Reçete Arşivi (`FrmMuayeneRecete` & `ReceteReport`):**
   - Kırmızı alerji uyarı bandı, ilaç eklerken ve kayıt öncesinde çift aşamalı alerji-etken madde kontrolü, transaction içinde otomatik `ReceteKodu` üretimi, `XtraTabControl` üzerinde geçmiş e-reçeteler arşivi ve **DevExpress XtraReport (`XRBarCode` QR Kodlu)** e-reçete önizleme / PDF kaydetme.
   - *[Ekran Görüntüsü Yer Tutucusu]*
7. **Kullanıcı Yönetimi ve İşlem Logları (`FrmKullanicilar` & `FrmIslemLoglari` — Admin):**
   - Rol bazlı kullanıcı yönetimi, kendi hesabını silmeye karşı koruma ve tüm kritik işlemlerin `GridControl` üzerinden filtrelenebilir/Excel'e aktarılabilir denetim izi.
   - *[Ekran Görüntüsü Yer Tutucusu]*

---

## 7. Karşılaşılan Zorluklar ve Çözümler

1. **SQL Server Multiple Cascade Path Hatası:**
   - *Sorun:* `Hasta` ve `Doktor` sınıflarının ikisi de `Kisi` taban sınıfından türeyip aynı `Kisiler` tablosunda tutulduğu için `Randevu` tablosundan `Kisiler` tablosuna iki farklı FK ilişkisi oluştu ve SQL Server çoklu cascade delete hatası riski doğurdu.
   - *Çözüm:* `AppDbContext.OnModelCreating` içinde `Randevu -> Hasta` ve `Randevu -> Doktor` ilişkilerine `DeleteBehavior.Restrict`, `Kullanici -> Doktor` ilişkisine `DeleteBehavior.SetNull` uygulanarak sorun kalıcı olarak çözüldü.
2. **.NET 10.0 ile NuGet Paket Sürüm Uyumsuzluğu:**
   - *Sorun:* Varsayılan NuGet araması EF Core `11.0.1` sürümünü çekmek istediğinde `net10.0-windows` hedef çerçevesiyle `NU1202` uyumsuzluğu oluştu.
   - *Çözüm:* Tüm EF Core ve Configuration paketleri ile `dotnet-ef` aracı `10.0.16` sürümüne sabitlendi.
3. **Seed Kullanıcıların Geriye Dönük Şifre Uyumluluğu:**
   - *Sorun:* `PasswordHelper` (SHA-256 + random salt) eklendiğinde mevcut düz metin seed şifrelerin (`1234`) girişinin bozulmaması gerekiyordu.
   - *Çözüm:* `PasswordHelper.IsHashed` ve `VerifyPassword` ile hem hashli hem düz metin kayıtlar sabit zamanlı doğrulandı; seed kullanıcı ilk giriş yaptığında şifresi veritabanında otomatik olarak salted `SHA-256` hash'e yükseltildi.
4. **Muayene Ekranında Hasta Değişimi ve Alerji Güvenliği:**
   - *Sorun:* Hekim bir hasta için reçete taslağı hazırlarken kaydetmeden başka bir randevuya tıkladığında önceki ilaç listesinin taşınması alerji kontrolü riski oluşturabilirdi.
   - *Çözüm:* Randevu seçimi değiştiğinde aktif reçete taslağı otomatik sıfırlandı ve kayıt anında tüm reçete satırları için son bir toplu alerji güvenlik kapısı eklendi.
5. **Yerel AI Servisinin Kapalı Olma Durumu ve Doğal Dil JSON Ayrıştırma:**
   - *Sorun:* Yerel Ollama servisinin kapalı olması veya modelin JSON çıktısını Markdown kod bloklarıyla sarmalaması ayrıştırma hatalarına yol açabilirdi.
   - *Çözüm:* `KlinikAiService` içinde ağ/zaman aşımı istisnaları yakalanarak Türkçe yönlendirme mesajları döndürüldü; `FrmRandevular` içinde ise yanıttaki JSON bloğu güvenli biçimde ayıklanarak ayrıştırıldı.

---

## 8. Sonuç, GitHub Bilgileri ve Yapay Zeka Kullanım Beyanı

### Sonuç ve Bilinen Tasarım Kısıtları
Akıllı Klinik & Randevu / Reçete Asistanı; sağlam veri modeli, kapsüllenmiş doğrulama kuralları, çakışma ve alerji güvenlik mekanizmaları, tuzlanmış şifre güvenliği, kapsamlı denetim izi, modern DevExpress 26.1 Ribbon/Grid/Chart/XtraReport QR arayüzü ve 5 farklı Yapay Zeka karar destek yeteneği ile klinik süreçlerini uçtan uca destekleyen tam donanımlı bir masaüstü uygulamasına dönüşmüştür.

- **Bilinen Tasarım Kısıtı (TPH & Benzersiz TC Kimlik):** `Hasta` ve `Doktor` sınıfları OOP kalıtımını (Table Per Hierarchy) göstermek amacıyla tek `Kisiler` tablosunda ve benzersiz `TCKimlik` indeksiyle tutulmaktadır; bu nedenle aynı TC Kimlik numarasıyla bir kişinin aynı anda hem doktor hem hasta olarak kaydedilmesi kasıtlı olarak kısıtlanmıştır.

### GitHub Bilgileri
- **Depo Adresi:** `https://github.com/Osmanogutcu/AkilliKlinik`
- **Güvenlik Kontrolü:** Hassas ayarları barındıran `appsettings.json` dosyası `.gitignore` ile hariç tutulmuş, depoda yalnızca şablon niteliğindeki `appsettings.example.json` paylaşılmıştır.

### Yapay Zeka Kullanım Beyanı
Bu projenin geliştirme sürecinde mimari planlama, kod üretimi, hata ayıklama ve teknik dokümantasyon hazırlama aşamalarında yapay zeka destekli geliştirme araçlarından yararlanılmış; üretilen tüm kodlar derleme (`dotnet build`), veritabanı migration (`dotnet ef database update`) ve iş kuralları açısından doğrulanarak projeye entegre edilmiştir. Ayrıca uygulama içerisinde klinik karar destek amacıyla `IKlinikAiService` üzerinden Ollama/Gemini entegrasyonu sunulmakta olup yapay zeka çıktılarının yalnızca hekime yardımcı bilgilendirme niteliğinde olduğu kullanıcıya açıkça belirtilmektedir.
