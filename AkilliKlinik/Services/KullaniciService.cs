using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class KullaniciService
{
    private readonly AuditLogService _auditLogService = new();
    public List<Kullanici> TumKullanicilariGetir()
    {
        try
        {
            using var context = new AppDbContext();
            return context.Kullanicilar
                .Include(k => k.Doktor)
                .AsNoTracking()
                .OrderBy(k => k.Id)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Kullanıcılar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public (bool Basarili, string Mesaj) Ekle(Kullanici kullanici, string sifreTekrar, string? adminKullaniciAdi = null, string? adminSifre = null)
    {
        try
        {
            bool aktifAdminMi = AuthService.AktifKullanici?.Rol == KullaniciRolu.Admin;
            if (!aktifAdminMi)
            {
                var authService = new AuthService();
                if (!authService.AdminKimlikDogrula(adminKullaniciAdi ?? string.Empty, adminSifre ?? string.Empty))
                {
                    return (false, "Yeni kullanıcı hesabı yalnızca Admin yetkisi veya geçerli Admin onayı ile oluşturulabilir.");
                }
            }

            if (string.IsNullOrWhiteSpace(kullanici.KullaniciAdi))
            {
                return (false, "Kullanıcı adı boş bırakılamaz.");
            }

            if (string.IsNullOrWhiteSpace(kullanici.Sifre) || kullanici.Sifre.Length < 4)
            {
                return (false, "Şifre en az 4 karakter olmalıdır.");
            }

            if (kullanici.Sifre != sifreTekrar)
            {
                return (false, "Şifre ve şifre tekrarı eşleşmiyor.");
            }

            if (kullanici.Rol == KullaniciRolu.Doktor && !kullanici.DoktorId.HasValue)
            {
                return (false, "Doktor rolü için bir doktor seçilmelidir.");
            }

            if (kullanici.Rol != KullaniciRolu.Doktor)
            {
                kullanici.DoktorId = null;
            }

            kullanici.KullaniciAdi = kullanici.KullaniciAdi.Trim();

            using var context = new AppDbContext();
            bool mevcutMu = context.Kullanicilar.Any(k => k.KullaniciAdi == kullanici.KullaniciAdi);
            if (mevcutMu)
            {
                return (false, "Bu kullanıcı adı zaten kullanılmaktadır.");
            }

            kullanici.Sifre = PasswordHelper.HashPassword(kullanici.Sifre);

            var repository = new Repository<Kullanici>(context);
            repository.Add(kullanici);
            _auditLogService.LogKaydet("Kullanıcı Oluşturma", $"'{kullanici.KullaniciAdi}' ({kullanici.Rol}) hesabı oluşturuldu.");
            return (true, "Yeni kullanıcı hesabı başarıyla oluşturuldu.");
        }
        catch (Exception ex)
        {
            return (false, $"Kullanıcı eklenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Guncelle(Kullanici kullanici, string sifreTekrar)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(kullanici.KullaniciAdi))
            {
                return (false, "Kullanıcı adı boş bırakılamaz.");
            }

            if (kullanici.Rol == KullaniciRolu.Doktor && !kullanici.DoktorId.HasValue)
            {
                return (false, "Doktor rolü için bir doktor seçilmelidir.");
            }

            using var context = new AppDbContext();
            var mevcut = context.Kullanicilar.Find(kullanici.Id);
            if (mevcut == null)
            {
                return (false, "Güncellenecek kullanıcı bulunamadı.");
            }

            if (mevcut.Rol == KullaniciRolu.Admin && kullanici.Rol != KullaniciRolu.Admin)
            {
                int adminSayisi = context.Kullanicilar.Count(k => k.Rol == KullaniciRolu.Admin);
                if (adminSayisi <= 1)
                {
                    return (false, "Sistemdeki son Admin kullanıcısının rolü değiştirilemez.");
                }
            }

            string yeniAd = kullanici.KullaniciAdi.Trim();
            bool baskaKayittaVar = context.Kullanicilar.Any(k => k.KullaniciAdi == yeniAd && k.Id != kullanici.Id);
            if (baskaKayittaVar)
            {
                return (false, "Bu kullanıcı adı başka bir hesapta kullanılmaktadır.");
            }

            if (!string.IsNullOrWhiteSpace(kullanici.Sifre))
            {
                if (kullanici.Sifre.Length < 4)
                {
                    return (false, "Yeni şifre en az 4 karakter olmalıdır.");
                }

                if (kullanici.Sifre != sifreTekrar)
                {
                    return (false, "Şifre ve şifre tekrarı eşleşmiyor.");
                }

                mevcut.Sifre = PasswordHelper.HashPassword(kullanici.Sifre);
            }

            mevcut.KullaniciAdi = yeniAd;
            mevcut.Rol = kullanici.Rol;
            mevcut.DoktorId = kullanici.Rol == KullaniciRolu.Doktor ? kullanici.DoktorId : null;

            context.SaveChanges();
            _auditLogService.LogKaydet("Kullanıcı Güncelleme", $"'{mevcut.KullaniciAdi}' (Id: {mevcut.Id}, Rol: {mevcut.Rol}) hesabı güncellendi.");
            return (true, "Kullanıcı bilgileri başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            return (false, $"Kullanıcı güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Sil(int id)
    {
        try
        {
            if (AuthService.AktifKullanici != null && AuthService.AktifKullanici.Id == id)
            {
                return (false, "Aktif olarak oturum açmış kendi hesabınızı silemezsiniz.");
            }

            using var context = new AppDbContext();
            var silinecek = context.Kullanicilar.Find(id);
            if (silinecek == null)
            {
                return (false, "Silinecek kullanıcı bulunamadı.");
            }

            if (silinecek.Rol == KullaniciRolu.Admin && context.Kullanicilar.Count(k => k.Rol == KullaniciRolu.Admin) <= 1)
            {
                return (false, "Sistemdeki son Admin hesabı silinemez.");
            }

            var repository = new Repository<Kullanici>(context);
            repository.Delete(silinecek);
            _auditLogService.LogKaydet("Kullanıcı Silme", $"'{silinecek.KullaniciAdi}' (Id: {id}) hesabı silindi.");
            return (true, "Kullanıcı hesabı başarıyla silindi.");
        }
        catch (Exception ex)
        {
            return (false, $"Kullanıcı silinirken hata oluştu: {ex.Message}");
        }
    }
}

