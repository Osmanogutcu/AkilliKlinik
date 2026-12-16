using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class DoktorService
{
    public List<Doktor> TumDoktorlariGetir()
    {
        try
        {
            using var context = new AppDbContext();
            var repository = new Repository<Doktor>(context);
            return repository.GetAll();
        }
        catch (Exception ex)
        {
            throw new Exception($"Doktorlar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public Doktor? IdIleGetir(int id)
    {
        try
        {
            using var context = new AppDbContext();
            var repository = new Repository<Doktor>(context);
            return repository.GetById(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Doktor bilgisi getirilirken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<Doktor> BransaGoreGetir(string brans)
    {
        try
        {
            using var context = new AppDbContext();
            if (string.IsNullOrWhiteSpace(brans))
            {
                return context.Doktorlar.AsNoTracking().ToList();
            }

            string aranan = brans.Trim().ToLower();
            return context.Doktorlar
                .AsNoTracking()
                .Where(d => d.Brans.ToLower().Contains(aranan))
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Branşa göre doktorlar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<string> BranslariGetir()
    {
        try
        {
            using var context = new AppDbContext();
            return context.Doktorlar
                .AsNoTracking()
                .Select(d => d.Brans)
                .Distinct()
                .OrderBy(b => b)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Branşlar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public (bool Basarili, string Mesaj) Ekle(Doktor doktor)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(doktor.Ad) || string.IsNullOrWhiteSpace(doktor.Soyad) || string.IsNullOrWhiteSpace(doktor.Brans))
            {
                return (false, "Doktor adı, soyadı ve branş alanları zorunludur.");
            }

            using var context = new AppDbContext();
            bool tcMevcut = context.Kisiler.Any(k => k.TCKimlik == doktor.TCKimlik);
            if (tcMevcut)
            {
                return (false, "Bu TC Kimlik numarası ile kayıtlı bir kişi zaten mevcut.");
            }

            var repository = new Repository<Doktor>(context);
            repository.Add(doktor);
            return (true, "Doktor kaydı başarıyla oluşturuldu.");
        }
        catch (Exception ex)
        {
            return (false, $"Doktor eklenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Guncelle(Doktor doktor)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(doktor.Ad) || string.IsNullOrWhiteSpace(doktor.Soyad) || string.IsNullOrWhiteSpace(doktor.Brans))
            {
                return (false, "Doktor adı, soyadı ve branş alanları zorunludur.");
            }

            using var context = new AppDbContext();
            bool baskaKayittaVar = context.Kisiler.Any(k => k.TCKimlik == doktor.TCKimlik && k.Id != doktor.Id);
            if (baskaKayittaVar)
            {
                return (false, "Bu TC Kimlik numarası başka bir kayıtta kullanılmaktadır.");
            }

            var repository = new Repository<Doktor>(context);
            repository.Update(doktor);
            return (true, "Doktor bilgileri başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            return (false, $"Doktor güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Sil(int id)
    {
        try
        {
            using var context = new AppDbContext();
            bool randevusuVar = context.Randevular.Any(r => r.DoktorId == id);
            if (randevusuVar)
            {
                return (false, "Randevu kaydı bulunan bir doktor silinemez.");
            }

            var repository = new Repository<Doktor>(context);
            repository.Delete(id);
            return (true, "Doktor kaydı başarıyla silindi.");
        }
        catch (DbUpdateException ex)
        {
            return (false, $"İlişkili kayıtlar nedeniyle doktor silinemedi: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"Doktor silinirken hata oluştu: {ex.Message}");
        }
    }
}

