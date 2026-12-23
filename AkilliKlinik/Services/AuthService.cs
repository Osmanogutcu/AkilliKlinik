using System.Collections.Concurrent;
using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class AuthService
{
    private const int MaksimumBasarisizDeneme = 5;
    private static readonly TimeSpan KilitSuresi = TimeSpan.FromMinutes(1);
    private static readonly ConcurrentDictionary<string, (int DenemeSayisi, DateTime? KilitBitis)> _girisDenemeleri = new(StringComparer.OrdinalIgnoreCase);

    private readonly AuditLogService _auditLogService = new();

    public static Kullanici? AktifKullanici { get; private set; }

    public static bool VarsayilanSifreUyarisi { get; private set; }

    public (bool Basarili, string Mesaj, Kullanici? Kullanici) GirisYap(string kullaniciAdi, string sifre)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                return (false, "Kullanıcı adı ve şifre boş bırakılamaz.", null);
            }

            string temizAd = kullaniciAdi.Trim();

            if (_girisDenemeleri.TryGetValue(temizAd, out var durum)
                && durum.KilitBitis.HasValue
                && durum.KilitBitis.Value > DateTime.Now)
            {
                int kalanSaniye = (int)Math.Ceiling((durum.KilitBitis.Value - DateTime.Now).TotalSeconds);
                return (false, $"Çok fazla başarısız giriş denemesi. Lütfen {kalanSaniye} saniye sonra tekrar deneyiniz.", null);
            }

            using var context = new AppDbContext();
            var kullanici = context.Kullanicilar
                .Include(k => k.Doktor)
                .FirstOrDefault(k => k.KullaniciAdi == temizAd);

            if (kullanici == null || !PasswordHelper.VerifyPassword(sifre, kullanici.Sifre))
            {
                BasarisizDenemeKaydet(temizAd);
                _auditLogService.LogKaydet("Başarısız Giriş", $"'{temizAd}' kullanıcı adı ile başarısız giriş denemesi yapıldı.");
                return (false, "Kullanıcı adı veya şifre hatalı.", null);
            }

            _girisDenemeleri.TryRemove(temizAd, out _);

            if (!PasswordHelper.IsStrongHash(kullanici.Sifre))
            {
                kullanici.Sifre = PasswordHelper.HashPassword(sifre);
                context.SaveChanges();
            }

            VarsayilanSifreUyarisi = string.Equals(sifre, "1234", StringComparison.Ordinal);
            AktifKullanici = kullanici;
            _auditLogService.LogKaydet("Giriş", $"'{kullanici.KullaniciAdi}' kullanıcısı sisteme giriş yaptı.");
            return (true, "Giriş başarılı.", kullanici);
        }
        catch (Exception ex)
        {
            return (false, $"Giriş işlemi sırasında veritabanı hatası oluştu: {ex.Message}", null);
        }
    }

    public bool AdminKimlikDogrula(string adminKullaniciAdi, string adminSifre)
    {
        if (string.IsNullOrWhiteSpace(adminKullaniciAdi) || string.IsNullOrWhiteSpace(adminSifre))
        {
            return false;
        }

        string temizAd = adminKullaniciAdi.Trim();
        if (_girisDenemeleri.TryGetValue(temizAd, out var durum)
            && durum.KilitBitis.HasValue
            && durum.KilitBitis.Value > DateTime.Now)
        {
            return false;
        }

        using var context = new AppDbContext();
        var admin = context.Kullanicilar
            .AsNoTracking()
            .FirstOrDefault(k => k.KullaniciAdi == temizAd && k.Rol == KullaniciRolu.Admin);

        if (admin == null || !PasswordHelper.VerifyPassword(adminSifre, admin.Sifre))
        {
            BasarisizDenemeKaydet(temizAd);
            _auditLogService.LogKaydet("Başarısız Admin Onayı", $"'{temizAd}' için başarısız Admin kayıt onayı denemesi yapıldı.");
            return false;
        }

        _girisDenemeleri.TryRemove(temizAd, out _);
        return true;
    }

    private static void BasarisizDenemeKaydet(string kullaniciAdi)
    {
        _girisDenemeleri.AddOrUpdate(
            kullaniciAdi,
            _ => (1, null),
            (_, mevcut) =>
            {
                int yeniSayi = mevcut.DenemeSayisi + 1;
                if (yeniSayi >= MaksimumBasarisizDeneme)
                {
                    return (0, DateTime.Now.Add(KilitSuresi));
                }

                return (yeniSayi, null);
            });
    }

    public static void CikisYap()
    {
        if (AktifKullanici != null)
        {
            new AuditLogService().LogKaydet("Çıkış", $"'{AktifKullanici.KullaniciAdi}' kullanıcısı oturumu kapattı.");
        }

        AktifKullanici = null;
        VarsayilanSifreUyarisi = false;
    }
}
