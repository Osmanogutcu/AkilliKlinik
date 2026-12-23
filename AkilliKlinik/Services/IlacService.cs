using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class IlacService
{
    private readonly AuditLogService _auditLogService = new();

    public List<Ilac> TumIlaclariGetir()
    {
        try
        {
            using var context = new AppDbContext();
            return context.Ilaclar
                .AsNoTracking()
                .OrderBy(i => i.Ad)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"İlaçlar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public (bool Basarili, string Mesaj) Ekle(Ilac ilac)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ilac.Barkod) || string.IsNullOrWhiteSpace(ilac.Ad) || string.IsNullOrWhiteSpace(ilac.EtkenMadde))
            {
                return (false, "Barkod, ilaç adı ve etken madde alanları zorunludur.");
            }

            ilac.Barkod = ilac.Barkod.Trim();
            ilac.Ad = ilac.Ad.Trim();
            ilac.EtkenMadde = ilac.EtkenMadde.Trim();

            using var context = new AppDbContext();
            if (context.Ilaclar.Any(i => i.Barkod == ilac.Barkod))
            {
                return (false, "Bu barkod numarası ile kayıtlı bir ilaç zaten mevcut.");
            }

            var repository = new Repository<Ilac>(context);
            repository.Add(ilac);
            _auditLogService.LogKaydet("İlaç Ekleme", $"'{ilac.Ad}' (Barkod: {ilac.Barkod}, Etken Madde: {ilac.EtkenMadde}) eklendi.");
            return (true, "İlaç kaydı başarıyla oluşturuldu.");
        }
        catch (Exception ex)
        {
            return (false, $"İlaç eklenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Guncelle(Ilac ilac)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ilac.Barkod) || string.IsNullOrWhiteSpace(ilac.Ad) || string.IsNullOrWhiteSpace(ilac.EtkenMadde))
            {
                return (false, "Barkod, ilaç adı ve etken madde alanları zorunludur.");
            }

            ilac.Barkod = ilac.Barkod.Trim();
            ilac.Ad = ilac.Ad.Trim();
            ilac.EtkenMadde = ilac.EtkenMadde.Trim();

            using var context = new AppDbContext();
            if (context.ReceteDetaylari.Any(rd => rd.IlacId == ilac.Id))
            {
                return (false, "Reçetelerde kullanılmış bir ilacın bilgileri geçmiş reçete doğruluğunu korumak için değiştirilemez. Yeni formülasyon için yeni ilaç kaydı ekleyiniz.");
            }

            if (context.Ilaclar.Any(i => i.Barkod == ilac.Barkod && i.Id != ilac.Id))
            {
                return (false, "Bu barkod numarası başka bir ilaç kaydında kullanılmaktadır.");
            }

            var repository = new Repository<Ilac>(context);
            repository.Update(ilac);
            _auditLogService.LogKaydet("İlaç Güncelleme", $"'{ilac.Ad}' (Id: {ilac.Id}, Etken Madde: {ilac.EtkenMadde}) güncellendi.");
            return (true, "İlaç bilgileri başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            return (false, $"İlaç güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Sil(int id)
    {
        try
        {
            using var context = new AppDbContext();
            if (context.ReceteDetaylari.Any(rd => rd.IlacId == id))
            {
                return (false, "Reçetelerde kullanılmış bir ilaç kaydı silinemez.");
            }

            var ilac = context.Ilaclar.Find(id);
            if (ilac == null)
            {
                return (false, "Silinecek ilaç kaydı bulunamadı.");
            }

            string ad = ilac.Ad;
            string barkod = ilac.Barkod;
            var repository = new Repository<Ilac>(context);
            repository.Delete(ilac);

            _auditLogService.LogKaydet("İlaç Silme", $"'{ad}' (Barkod: {barkod}, Id: {id}) kaydı silindi.");
            return (true, "İlaç kaydı başarıyla silindi.");
        }
        catch (DbUpdateException ex)
        {
            return (false, $"İlişkili kayıtlar nedeniyle ilaç silinemedi: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"İlaç silinirken hata oluştu: {ex.Message}");
        }
    }
}

