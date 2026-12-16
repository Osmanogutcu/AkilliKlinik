using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class AuthService
{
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
                .AsNoTracking()
                .FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi.Trim() && k.Sifre == sifre);

            if (kullanici == null)
            {
                return (false, "Kullanıcı adı veya şifre hatalı.", null);
            }

            AktifKullanici = kullanici;
            return (true, "Giriş başarılı.", kullanici);
        }
        catch (Exception ex)
        {
            return (false, $"Giriş işlemi sırasında veritabanı hatası oluştu: {ex.Message}", null);
        }
    }

    public static void CikisYap()
    {
        AktifKullanici = null;
    }
}

