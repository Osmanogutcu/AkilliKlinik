using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class RandevuService
{
    private readonly AuditLogService _auditLogService = new();

    public static string DurumMetni(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "Bekliyor",
        RandevuDurumu.Muayenede => "Muayenede",
        RandevuDurumu.Tamamlandi => "Tamamlandı",
        RandevuDurumu.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };
    public (bool Basarili, string Mesaj, List<DateTime> OnerilenSaatler) RandevuOlustur(Randevu randevu)
    {
        try
        {
            if (AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor)
            {
                if (!AuthService.AktifKullanici.DoktorId.HasValue || AuthService.AktifKullanici.DoktorId.Value != randevu.DoktorId)
                {
                    return (false, "Doktor kullanıcıları yalnızca kendilerine ait randevu oluşturabilir.", new List<DateTime>());
                }
            }

            if (randevu.RandevuTarihi < DateTime.Now.AddMinutes(-5))
            {
                return (false, "Geçmiş tarih ve saate randevu oluşturulamaz.", new List<DateTime>());
            }

            if (randevu.RandevuTarihi.Hour < 9 || randevu.RandevuTarihi.Hour >= 17 || randevu.RandevuTarihi.Minute % 30 != 0)
            {
                return (false, "Randevular yalnızca 09:00 - 17:00 mesai saatleri içinde 30 dakikalık zaman dilimlerine oluşturulabilir.", new List<DateTime>());
            }

            using var context = new AppDbContext();
            using var transaction = context.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);

            DateTime gunBaslangic = randevu.RandevuTarihi.Date;
            DateTime gunBitis = gunBaslangic.AddDays(1);

            var aktifRandevular = context.Randevular
                .Where(r => r.DoktorId == randevu.DoktorId
                            && r.Durum != RandevuDurumu.IptalEdildi
                            && r.RandevuTarihi >= gunBaslangic
                            && r.RandevuTarihi < gunBitis)
                .ToList();

            bool cakismaVar = aktifRandevular.Any(r =>
                Math.Abs((r.RandevuTarihi - randevu.RandevuTarihi).TotalMinutes) < 30);

            if (cakismaVar)
            {
                var bosSaatler = BosSaatleriHesapla(aktifRandevular, randevu.RandevuTarihi, 5);
                string oneriMetni = bosSaatler.Any()
                    ? $" En yakın boş saatler: {string.Join(", ", bosSaatler.Select(s => s.ToString("HH:mm")))}"
                    : " Seçilen gün için boş saat dilimi bulunmamaktadır.";

                return (false, $"Seçilen doktorun bu 30 dakikalık saat diliminde aktif bir randevusu bulunmaktadır.{oneriMetni}", bosSaatler);
            }

            var hastaAktifRandevulari = context.Randevular
                .Where(r => r.HastaId == randevu.HastaId
                            && r.Durum != RandevuDurumu.IptalEdildi
                            && r.RandevuTarihi >= gunBaslangic
                            && r.RandevuTarihi < gunBitis)
                .ToList();

            bool hastaCakismaVar = hastaAktifRandevulari.Any(r =>
                Math.Abs((r.RandevuTarihi - randevu.RandevuTarihi).TotalMinutes) < 30);

            if (hastaCakismaVar)
            {
                return (false, "Seçilen hastanın aynı 30 dakikalık saat diliminde başka bir aktif randevusu bulunmaktadır.", new List<DateTime>());
            }

            randevu.Durum = RandevuDurumu.Bekliyor;
            context.Randevular.Add(randevu);
            context.SaveChanges();
            transaction.Commit();

            _auditLogService.LogKaydet("Randevu Oluşturma", $"Randevu Id: {randevu.Id}, Hasta Id: {randevu.HastaId}, Doktor Id: {randevu.DoktorId}, Tarih: {randevu.RandevuTarihi:dd.MM.yyyy HH:mm}");

            return (true, "Randevu başarıyla oluşturuldu.", new List<DateTime>());
        }
        catch (Exception ex) when (ex.GetBaseException() is Microsoft.Data.SqlClient.SqlException { Number: 1205 })
        {
            return (false, "Aynı saat dilimi için eşzamanlı bir randevu işlemi algılandı. Lütfen saat uygunluğunu kontrol ederek tekrar deneyiniz.", new List<DateTime>());
        }
        catch (Exception ex)
        {
            return (false, $"Randevu oluşturulurken hata oluştu: {ex.Message}", new List<DateTime>());
        }
    }

    public List<DateTime> EnYakinBosSaatleriBul(int doktorId, DateTime tarih, int adet = 5)
    {
        try
        {
            using var context = new AppDbContext();
            DateTime gunBaslangic = tarih.Date;
            DateTime gunBitis = gunBaslangic.AddDays(1);

            var aktifRandevular = context.Randevular
                .AsNoTracking()
                .Where(r => r.DoktorId == doktorId
                            && r.Durum != RandevuDurumu.IptalEdildi
                            && r.RandevuTarihi >= gunBaslangic
                            && r.RandevuTarihi < gunBitis)
                .ToList();

            return BosSaatleriHesapla(aktifRandevular, tarih, adet);
        }
        catch (Exception ex)
        {
            throw new Exception($"Boş randevu saatleri hesaplanırken hata oluştu: {ex.Message}", ex);
        }
    }

    private List<DateTime> BosSaatleriHesapla(List<Randevu> aktifRandevular, DateTime hedefTarih, int adet)
    {
        var bosSaatler = new List<DateTime>();
        DateTime mesaiBaslangic = hedefTarih.Date.AddHours(9);
        DateTime mesaiBitis = hedefTarih.Date.AddHours(17);

        DateTime enErkenGecerliSaat = DateTime.Now.AddMinutes(-5);
        for (DateTime slot = mesaiBaslangic; slot < mesaiBitis; slot = slot.AddMinutes(30))
        {
            if (slot < enErkenGecerliSaat)
            {
                continue;
            }

            bool dolu = aktifRandevular.Any(r => Math.Abs((r.RandevuTarihi - slot).TotalMinutes) < 30);
            if (!dolu)
            {
                bosSaatler.Add(slot);
            }
        }

        return bosSaatler
            .OrderBy(s => Math.Abs((s - hedefTarih).TotalMinutes))
            .ThenBy(s => s)
            .Take(adet)
            .ToList();
    }

    public (bool Basarili, string Mesaj) RandevuIptalEt(int randevuId)
    {
        return DurumGuncelle(randevuId, RandevuDurumu.IptalEdildi);
    }

    public (bool Basarili, string Mesaj) DurumGuncelle(int randevuId, RandevuDurumu yeniDurum)
    {
        try
        {
            using var context = new AppDbContext();
            var randevu = context.Randevular.Find(randevuId);
            if (randevu == null)
            {
                return (false, "Randevu kaydı bulunamadı.");
            }

            if (randevu.Durum == RandevuDurumu.Tamamlandi)
            {
                return (false, "Tamamlanmış bir randevunun durumu değiştirilemez veya iptal edilemez.");
            }

            if (randevu.Durum == RandevuDurumu.IptalEdildi && yeniDurum != RandevuDurumu.IptalEdildi)
            {
                return (false, "İptal edilmiş bir randevu muayeneye alınamaz. Lütfen yeni bir randevu oluşturunuz.");
            }

            if (yeniDurum == RandevuDurumu.Muayenede && randevu.RandevuTarihi.Date > DateTime.Today)
            {
                return (false, "Gelecek tarihli bir randevu muayeneye alınamaz.");
            }

            if (randevu.Durum == yeniDurum)
            {
                return (false, $"Randevu zaten '{DurumMetni(yeniDurum)}' durumunda.");
            }

            randevu.Durum = yeniDurum;
            context.SaveChanges();
            string islemTuru = yeniDurum == RandevuDurumu.IptalEdildi ? "Randevu İptali" : "Randevu Durum Güncelleme";
            _auditLogService.LogKaydet(islemTuru, $"Randevu Id: {randevuId} durumu '{DurumMetni(yeniDurum)}' olarak güncellendi.");
            return (true, $"Randevu durumu '{DurumMetni(yeniDurum)}' olarak güncellendi.");
        }
        catch (Exception ex)
        {
            return (false, $"Randevu durumu güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public List<Randevu> RandevulariFiltrele(int? doktorId = null, DateTime? tarih = null, RandevuDurumu? durum = null)
    {
        try
        {
            if (doktorId.HasValue && doktorId.Value <= 0)
            {
                return new List<Randevu>();
            }

            using var context = new AppDbContext();
            IQueryable<Randevu> sorgu = context.Randevular
                .Include(r => r.Hasta)
                .Include(r => r.Doktor)
                .Include(r => r.Muayene)
                .AsNoTracking();

            if (doktorId.HasValue)
            {
                sorgu = sorgu.Where(r => r.DoktorId == doktorId.Value);
            }

            if (tarih.HasValue)
            {
                DateTime gunBaslangic = tarih.Value.Date;
                DateTime gunBitis = gunBaslangic.AddDays(1);
                sorgu = sorgu.Where(r => r.RandevuTarihi >= gunBaslangic && r.RandevuTarihi < gunBitis);
            }

            if (durum.HasValue)
            {
                sorgu = sorgu.Where(r => r.Durum == durum.Value);
            }

            return sorgu.OrderBy(r => r.RandevuTarihi).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Randevular filtrelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<Randevu> TumRandevulariGetir()
    {
        return RandevulariFiltrele();
    }

    public Randevu? IdIleGetir(int id)
    {
        try
        {
            using var context = new AppDbContext();
            return context.Randevular
                .Include(r => r.Hasta)
                .Include(r => r.Doktor)
                .Include(r => r.Muayene)
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Randevu detayı getirilirken hata oluştu: {ex.Message}", ex);
        }
    }
}

