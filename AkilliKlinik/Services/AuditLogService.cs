using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class AuditLogService
{
    public void LogKaydet(string islemTuru, string detay)
    {
        try
        {
            var aktif = AuthService.AktifKullanici;
            var log = new IslemLog
            {
                KullaniciAdi = aktif?.KullaniciAdi ?? "Sistem",
                Rol = aktif?.Rol.ToString() ?? "Sistem",
                IslemTuru = islemTuru,
                Detay = detay,
                Tarih = DateTime.Now
            };

            using var context = new AppDbContext();
            context.IslemLoglar.Add(log);
            context.SaveChanges();
        }
        catch
        {
        }
    }

    public List<IslemLog> TumLoglariGetir(string? islemTuru = null, int maxKayit = 200)
    {
        try
        {
            using var context = new AppDbContext();
            IQueryable<IslemLog> sorgu = context.IslemLoglar.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(islemTuru))
            {
                string aranan = islemTuru.Trim().ToLower();
                sorgu = sorgu.Where(l => l.IslemTuru.ToLower().Contains(aranan));
            }

            return sorgu
                .OrderByDescending(l => l.Tarih)
                .Take(maxKayit)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"İşlem logları listelenirken hata oluştu: {ex.Message}", ex);
        }
    }
}

