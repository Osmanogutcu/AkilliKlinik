# Akıllı Klinik & Randevu / Reçete Asistanı — Proje Teknik Raporu (Taslak)

---

## 1. Kapak Bilgileri ve Proje Özeti

- **Proje Adı:** Akıllı Klinik & Randevu / Reçete Asistanı
- **Platform:** .NET 10.0 Windows Forms (C#) Masaüstü Uygulaması
- **GitHub Deposu:** `https://github.com/Osmanogutcu/AkilliKlinik`
- **Hazırlayan:** *(Öğrenci Adı Soyadı / Numarası — Sunum öncesinde doldurulacaktır)*
- **Ders / Dönem:** *(Ders Adı / 2026-2027 Güz Dönemi)*

### Proje Özeti
**Akıllı Klinik & Randevu / Reçete Asistanı**, poliklinik ve özel kliniklerin hasta kayıt, çakışma kontrollü randevu planlama, alerji uyarılı muayene ve reçete oluşturma süreçlerini tek bir masaüstü uygulamasında dijitalleştirmek amacıyla geliştirilmiştir. Uygulama, klasik CRUD işlemlerinin ötesinde rol tabanlı erişim kontrolü (`Admin`, `Sekreter`, `Doktor`), `SHA-256 + Random Salt` parola güvenliği, işlem denetim izi (`Audit Log`), rapor veri sağlayıcı katmanı (`IRaporVeriService`) ve yerel/bulut Yapay Zeka karar destek modülü (`Ollama` / `Google Gemini`) içerir.

---

## 2. Kullanılan Teknolojiler

| Kategori | Teknoloji / Paket | Kullanım Amacı |
| :--- | :--- | :--- |
| **Çalışma Zamanı ve Dil** | .NET 10.0 (`net10.0-windows`), C# | Masaüstü uygulama geliştirme ve modern C# özellikleri |
| **Arayüz Altyapısı** | Windows Forms + **DevExpress WinForms / XtraReport** *(21 Aralık geçişi planlı)* | Form tabanlı kullanıcı arayüzü ve raporlama |
| **ORM & Veri Erişimi** | `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.16`), `Microsoft.EntityFrameworkCore.Tools` (`10.0.16`) | Code-First veritabanı tasarımı, LINQ sorguları, Migration yönetimi |
| **Veritabanı** | Microsoft SQL Server (`.\SQLEXPRESS`, `AkilliKlinikDb`) | İlişkisel veri saklama, indeksleme ve transaction yönetimi |
| **Yapılandırma** | `Microsoft.Extensions.Configuration.Json` (`10.0.16`) | `appsettings.json` üzerinden bağlantı dizesi ve AI ayarlarının okunması |
| **Güvenlik** | `System.Security.Cryptography` (`SHA256`, `RandomNumberGenerator`, `CryptographicOperations.FixedTimeEquals`) | Tuzlanmış parola hashleme ve zamanlama saldırısına dayanıklı doğrulama |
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
- **Polimorfizm (Polymorphism):** `Hasta` ve `Doktor` sınıfları `RolBilgisiGetir()` metodunu kendi bağlamlarına göre `override` ederek farklı formatlarda bilgi döndürür.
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
- **Data:** `AppDbContext`, Fluent API kısıtlamaları, Seed Data ve `Repository<T>`.
- **Services:** Tüm iş kuralları (`AuthService`, `PasswordHelper`, `KullaniciService`, `HastaService`, `DoktorService`, `RandevuService`, `MuayeneReceteService`, `AuditLogService`, `RaporVeriService`, `KlinikAiService`).
- **Forms:** Doğrudan `AppDbContext` erişimi olmayan, yalnızca servis katmanıyla konuşan WinForms ekranları.
- **Reports:** DevExpress `XtraReport` veri kaynakları için hazırlanan DTO sınıfları (`ReceteRaporDto`, `BransRandevuIstatistikDto`, `EnSikIlacDto`).

### Yapay Zeka (AI) Entegrasyonu — `KlinikAiService`
`IKlinikAiService` üzerinden 5 temel karar destek yeteneği sunulur:
1. `PoliklinikVeOnTaniOnerAsync`: Hasta şikayeti, yaş ve kronik hastalıklara göre poliklinik/ön tanı önerisi.
2. `IlacAlerjiVeEtkilesimAnaliziAsync`: Seçilen ilaçlar ile hastanın alerji/kronik hastalık profilinin etkileşim analizi.
3. `HastaGecmisiOzetleAsync`: Hastanın geçmiş muayene kayıtlarından hekim için hızlı klinik özet.
4. `HastaBilgilendirmeNotuUretAsync`: Teşhis ve yazılan ilaçları hastanın anlayacağı sade Türkçe talimat notuna dönüştürme.
5. `DogalDilFiltreIsteAsync`: Doğal Türkçe randevu arama cümlesini yapılandırılmış JSON filtresine dönüştürme.

Sağlayıcı seçimi `appsettings.json` içindeki `AiSettings:Provider` anahtarı ile (`Ollama` veya `Gemini`) kod değişikliği olmadan yapılabilir. Servis kapalıysa veya API anahtarı tanımlı değilse `try/catch` yapısı sayesinde uygulama çökmez ve kullanıcıya anlaşılır Türkçe bilgi mesajı verir.

---

## 6. Ekran Akışları *(21 Aralık DevExpress Geçişi İçin Yer Tutuculu)*

1. **Giriş ve Kayıt Ekranı (`FrmLogin` & `FrmKayitOl`):**
   - Kullanıcı adı/şifre doğrulaması (`AuthService` + `PasswordHelper`), yeni `Sekreter`/`Doktor` hesabı oluşturma.
   - *[Ekran Görüntüsü Yer Tutucusu — 21 Aralık DevExpress XtraForm / TextEdit / SimpleButton geçişi sonrası eklenecektir]*
2. **Ana Kabuk Ekran (`FrmAnaEkran`):**
   - Rol tabanlı menü görünürlüğü (`Admin`, `Sekreter`, `Doktor`) ve oturum kapatma.
   - *[Ekran Görüntüsü Yer Tutucusu — DevExpress AccordionControl / RibbonForm geçişi sonrası eklenecektir]*
3. **Klinik Özet Paneli (`FrmDashboard`):**
   - Toplam hasta, toplam doktor, bugünkü ve bekleyen randevu özet kartları ile günlük randevu listesi.
   - *[Ekran Görüntüsü Yer Tutucusu — DevExpress TileControl / ChartControl geçişi sonrası eklenecektir]*
4. **Hasta Yönetimi (`FrmHastalar`):**
   - TC Kimlik Mod 10 doğrulamalı CRUD, arama ve AI hasta geçmişi özeti.
   - *[Ekran Görüntüsü Yer Tutucusu — DevExpress GridControl geçişi sonrası eklenecektir]*
5. **Randevu İşlemleri (`FrmRandevular`):**
   - Doktor/tarih filtreleme, 30 dakikalık çakışma engeli + en yakın boş saat önerisi, durum güncelleme/iptal ve AI poliklinik önerisi.
   - *[Ekran Görüntüsü Yer Tutucusu — DevExpress Scheduler / GridControl geçişi sonrası eklenecektir]*
6. **Muayene & Reçete (`FrmMuayeneRecete`):**
   - Kırmızı alerji uyarı bandı, ilaç eklerken anlık alerji-etken madde kontrolü, otomatik `ReceteKodu` üretimiyle transaction içinde kayıt, AI ilaç-alerji analizi ve AI geçmiş özeti.
   - *[Ekran Görüntüsü Yer Tutucusu — DevExpress GridControl & XtraReport Reçete Önizleme sonrası eklenecektir]*
7. **Kullanıcı Yönetimi (`FrmKullanicilar` — Yalnızca Admin):**
   - Kullanıcı listeleme, ekleme, şifre güncelleme ve kendi hesabını silmeye karşı korumalı silme.
   - *[Ekran Görüntüsü Yer Tutucusu — DevExpress GridControl geçişi sonrası eklenecektir]*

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
4. **Yerel AI Servisinin Kapalı Olma Durumu:**
   - *Sorun:* Demo veya test sırasında yerel Ollama servisinin kapalı olması veya Gemini API anahtarının girilmemiş olması uygulamada ağ istisnalarına yol açabilirdi.
   - *Çözüm:* `KlinikAiService` içinde `HttpRequestException` ve `TaskCanceledException` yakalanarak uygulamanın çökmesi engellendi ve kullanıcıya yönlendirici Türkçe durum mesajı döndürüldü.

---

## 8. Sonuç, GitHub Bilgileri ve Yapay Zeka Kullanım Beyanı

### Sonuç
Akıllı Klinik & Randevu / Reçete Asistanı; sağlam veri modeli, kapsüllenmiş doğrulama kuralları, çakışma ve alerji güvenlik mekanizmaları, tuzlanmış şifre güvenliği, denetim izi ve esnek Yapay Zeka entegrasyonu ile klinik süreçlerini uçtan uca destekleyen bir masaüstü uygulama mimarisine kavuşmuştur. İş mantığı tamamen servis katmanında ayrıştırıldığı için 21 Aralık'taki DevExpress UI ve XtraReport geçişi ek bir mimari yeniden yazım gerektirmeden doğrudan uygulanabilecektir.

### GitHub Bilgileri
- **Depo Adresi:** `https://github.com/Osmanogutcu/AkilliKlinik`
- **Güvenlik Kontrolü:** Hassas ayarları barındıran `appsettings.json` dosyası `.gitignore` ile hariç tutulmuş, depoda yalnızca şablon niteliğindeki `appsettings.example.json` paylaşılmıştır.

### Yapay Zeka Kullanım Beyanı
Bu projenin geliştirme sürecinde mimari planlama, kod üretimi, hata ayıklama ve teknik dokümantasyon hazırlama aşamalarında yapay zeka destekli geliştirme araçlarından yararlanılmış; üretilen tüm kodlar derleme (`dotnet build`), veritabanı migration (`dotnet ef database update`) ve iş kuralları açısından doğrulanarak projeye entegre edilmiştir. Ayrıca uygulama içerisinde klinik karar destek amacıyla `IKlinikAiService` üzerinden Ollama/Gemini entegrasyonu sunulmakta olup yapay zeka çıktılarının yalnızca hekime yardımcı bilgilendirme niteliğinde olduğu kullanıcıya açıkça belirtilmektedir.

