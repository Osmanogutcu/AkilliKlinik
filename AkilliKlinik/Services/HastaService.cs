using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class HastaService
{
    private readonly AuditLogService _auditLogService = new();
    public bool TcKimlikGecerliMi(string tcKimlik)
    {
        if (string.IsNullOrWhiteSpace(tcKimlik) || tcKimlik.Length != 11 || !tcKimlik.All(char.IsDigit))
        {
            return false;
        }

        if (tcKimlik[0] == '0')
        {
            return false;
        }

        int[] rakamlar = tcKimlik.Select(c => c - '0').ToArray();

        int tekToplam = rakamlar[0] + rakamlar[2] + rakamlar[4] + rakamlar[6] + rakamlar[8];
        int ciftToplam = rakamlar[1] + rakamlar[3] + rakamlar[5] + rakamlar[7];

        int onuncuHane = ((tekToplam * 7 - ciftToplam) % 10 + 10) % 10;
        if (rakamlar[9] != onuncuHane)
        {
            return false;
        }

        int ilkOnToplam = rakamlar.Take(10).Sum();
        int onBirinciHane = ilkOnToplam % 10;

        return rakamlar[10] == onBirinciHane;
    }

    public List<Hasta> TumHastalariGetir()
    {
        try
        {
            using var context = new AppDbContext();
            var repository = new Repository<Hasta>(context);
            return repository.GetAll();
        }
        catch (Exception ex)
        {
            throw new Exception($"Hastalar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public Hasta? IdIleGetir(int id)
    {
        try
        {
            using var context = new AppDbContext();
            var repository = new Repository<Hasta>(context);
            return repository.GetById(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Hasta bilgisi getirilirken hata oluştu: {ex.Message}", ex);
        }
    }

    public Hasta? TcIleGetir(string tcKimlik)
    {
        try
        {
            using var context = new AppDbContext();
            var repository = new Repository<Hasta>(context);
            return repository.Find(h => h.TCKimlik == tcKimlik).FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new Exception($"TC Kimlik ile hasta aranırken hata oluştu: {ex.Message}", ex);
        }
    }

    public (bool Basarili, string Mesaj) Ekle(Hasta hasta)
    {
        try
        {
            if (!TcKimlikGecerliMi(hasta.TCKimlik))
            {
                return (false, "Geçersiz TC Kimlik numarası. Lütfen 11 haneli geçerli bir TC Kimlik numarası giriniz.");
            }

            if (string.IsNullOrWhiteSpace(hasta.Ad) || string.IsNullOrWhiteSpace(hasta.Soyad))
            {
                return (false, "Hasta adı ve soyadı zorunludur.");
            }

            using var context = new AppDbContext();
            bool tcMevcut = context.Kisiler.Any(k => k.TCKimlik == hasta.TCKimlik);
            if (tcMevcut)
            {
                return (false, "Bu TC Kimlik numarası ile kayıtlı bir kişi zaten mevcut.");
            }

            var repository = new Repository<Hasta>(context);
            repository.Add(hasta);
            _auditLogService.LogKaydet("Hasta Ekleme", $"{hasta.TamAd} (TC: {hasta.TCKimlik}) hasta kaydı oluşturuldu.");
            return (true, "Hasta kaydı başarıyla oluşturuldu.");
        }
        catch (Exception ex)
        {
            return (false, $"Hasta eklenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Guncelle(Hasta hasta)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(hasta.Ad) || string.IsNullOrWhiteSpace(hasta.Soyad))
            {
                return (false, "Hasta adı ve soyadı zorunludur.");
            }

            using var context = new AppDbContext();
            var mevcutKayit = context.Hastalar.AsNoTracking().FirstOrDefault(h => h.Id == hasta.Id);
            if (mevcutKayit == null)
            {
                return (false, "Güncellenecek hasta kaydı bulunamadı.");
            }

            if (mevcutKayit.TCKimlik != hasta.TCKimlik && !TcKimlikGecerliMi(hasta.TCKimlik))
            {
                return (false, "Geçersiz TC Kimlik numarası. Lütfen 11 haneli geçerli bir TC Kimlik numarası giriniz.");
            }

            bool baskaKayittaVar = context.Kisiler.Any(k => k.TCKimlik == hasta.TCKimlik && k.Id != hasta.Id);
            if (baskaKayittaVar)
            {
                return (false, "Bu TC Kimlik numarası başka bir kayıtta kullanılmaktadır.");
            }

            var repository = new Repository<Hasta>(context);
            repository.Update(hasta);
            _auditLogService.LogKaydet("Hasta Güncelleme", $"{hasta.TamAd} (TC: {hasta.TCKimlik}, Id: {hasta.Id}) hasta bilgileri güncellendi.");
            return (true, "Hasta bilgileri başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            return (false, $"Hasta güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Basarili, string Mesaj) Sil(int id)
    {
        try
        {
            using var context = new AppDbContext();
            bool randevusuVar = context.Randevular.Any(r => r.HastaId == id);
            if (randevusuVar)
            {
                return (false, "Randevu kaydı bulunan bir hasta silinemez.");
            }

            var hasta = context.Hastalar.Find(id);
            var repository = new Repository<Hasta>(context);
            repository.Delete(id);
            if (hasta != null)
            {
                _auditLogService.LogKaydet("Hasta Silme", $"{hasta.TamAd} (TC: {hasta.TCKimlik}, Id: {id}) kaydı silindi.");
            }
            return (true, "Hasta kaydı başarıyla silindi.");
        }
        catch (DbUpdateException ex)
        {
            return (false, $"İlişkili kayıtlar nedeniyle hasta silinemedi: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"Hasta silinirken hata oluştu: {ex.Message}");
        }
    }
}

