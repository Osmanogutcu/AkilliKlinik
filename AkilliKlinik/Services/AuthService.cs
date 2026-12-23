using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class AuthService
{
    private readonly AuditLogService _auditLogService = new();

    public static Kullanici? AktifKullanici { get; private set; }

    public (bool Basarili, string Mesaj, Kullanici? Kullanici) GirisYap(string kullaniciAdi, string sifre)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                return (false, "Kullanıcı adı ve şifre boş bırakılamaz.", null);
            }

            using var context = new AppDbContext();
            var kullanici = context.Kullanicilar
                .Include(k => k.Doktor)
                .FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi.Trim());

            if (kullanici == null || !PasswordHelper.VerifyPassword(sifre, kullanici.Sifre))
            {
                _auditLogService.LogKaydet("Başarısız Giriş", $"'{kullaniciAdi.Trim()}' kullanıcı adı ile başarısız giriş denemesi yapıldı.");
                return (false, "Kullanıcı adı veya şifre hatalı.", null);
            }

            if (!PasswordHelper.IsHashed(kullanici.Sifre))
            {
                kullanici.Sifre = PasswordHelper.HashPassword(sifre);
                context.SaveChanges();
            }

            AktifKullanici = kullanici;
            _auditLogService.LogKaydet("Giriş", $"'{kullanici.KullaniciAdi}' kullanıcısı sisteme giriş yaptı.");
            return (true, "Giriş başarılı.", kullanici);
        }
        catch (Exception ex)
        {
            return (false, $"Giriş işlemi sırasında veritabanı hatası oluştu: {ex.Message}", null);
        }
    }

    public static void CikisYap()
    {
        if (AktifKullanici != null)
        {
            new AuditLogService().LogKaydet("Çıkış", $"'{AktifKullanici.KullaniciAdi}' kullanıcısı oturumu kapattı.");
        }

        AktifKullanici = null;
    }
}
