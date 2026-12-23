using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Reports;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class RaporVeriService : IRaporVeriService
{
    public ReceteRaporDto? ReceteDetayRaporuGetir(int receteId)
    {
        try
        {
            using var context = new AppDbContext();
            var recete = context.Receteler
                .Include(r => r.Muayene)
                    .ThenInclude(m => m!.Randevu)
                        .ThenInclude(rn => rn!.Hasta)
                .Include(r => r.Muayene)
                    .ThenInclude(m => m!.Randevu)
                        .ThenInclude(rn => rn!.Doktor)
                .Include(r => r.ReceteDetaylari)
                    .ThenInclude(rd => rd.Ilac)
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == receteId);

            return recete == null ? null : ReceteDtoDonustur(recete);
        }
        catch (Exception ex)
        {
            throw new Exception($"Reçete rapor verisi hazırlanırken hata oluştu: {ex.Message}", ex);
        }
    }

    public ReceteRaporDto? ReceteKoduIleRaporGetir(string receteKodu)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(receteKodu))
            {
                return null;
            }

            using var context = new AppDbContext();
            var recete = context.Receteler
                .Include(r => r.Muayene)
                    .ThenInclude(m => m!.Randevu)
                        .ThenInclude(rn => rn!.Hasta)
                .Include(r => r.Muayene)
                    .ThenInclude(m => m!.Randevu)
                        .ThenInclude(rn => rn!.Doktor)
                .Include(r => r.ReceteDetaylari)
                    .ThenInclude(rd => rd.Ilac)
                .AsNoTracking()
                .FirstOrDefault(r => r.ReceteKodu == receteKodu.Trim());

            return recete == null ? null : ReceteDtoDonustur(recete);
        }
        catch (Exception ex)
        {
            throw new Exception($"Reçete kodu ile rapor verisi getirilirken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<BransRandevuIstatistikDto> BransBazliRandevuSayilariGetir(DateTime? baslangic = null, DateTime? bitis = null, int? doktorId = null)
    {
        try
        {
            if (doktorId.HasValue && doktorId.Value <= 0)
            {
                return new List<BransRandevuIstatistikDto>();
            }

            using var context = new AppDbContext();
            IQueryable<Randevu> sorgu = context.Randevular
                .Include(r => r.Doktor)
                .AsNoTracking();

            if (doktorId.HasValue)
            {
                sorgu = sorgu.Where(r => r.DoktorId == doktorId.Value);
            }

            if (baslangic.HasValue)
            {
                sorgu = sorgu.Where(r => r.RandevuTarihi >= baslangic.Value.Date);
            }

            if (bitis.HasValue)
            {
                DateTime bitisSon = bitis.Value.Date.AddDays(1);
                sorgu = sorgu.Where(r => r.RandevuTarihi < bitisSon);
            }

            var veriler = sorgu.ToList();
            if (!veriler.Any())
            {
                return new List<BransRandevuIstatistikDto>();
            }

            return veriler
                .GroupBy(r => r.Doktor?.Brans ?? "Belirtilmemiş")
                .Select(g => new BransRandevuIstatistikDto
                {
                    Brans = g.Key,
                    ToplamRandevu = g.Count(),
                    TamamlananRandevu = g.Count(x => x.Durum == RandevuDurumu.Tamamlandi),
                    BekleyenRandevu = g.Count(x => x.Durum == RandevuDurumu.Bekliyor || x.Durum == RandevuDurumu.Muayenede),
                    IptalRandevu = g.Count(x => x.Durum == RandevuDurumu.IptalEdildi)
                })
                .OrderByDescending(x => x.ToplamRandevu)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Branş bazlı randevu istatistikleri hesaplanırken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<EnSikIlacDto> EnSikYazilanIlaclariGetir(int adet = 10, int? doktorId = null)
    {
        try
        {
            if (adet <= 0 || (doktorId.HasValue && doktorId.Value <= 0))
            {
                return new List<EnSikIlacDto>();
            }

            using var context = new AppDbContext();
            IQueryable<ReceteDetay> sorgu = context.ReceteDetaylari
                .Include(rd => rd.Ilac)
                .AsNoTracking();

            if (doktorId.HasValue)
            {
                sorgu = sorgu.Where(rd =>
                    rd.Recete != null
                    && rd.Recete.Muayene != null
                    && rd.Recete.Muayene.Randevu != null
                    && rd.Recete.Muayene.Randevu.DoktorId == doktorId.Value);
            }

            var detaylar = sorgu.ToList();

            if (!detaylar.Any())
            {
                return new List<EnSikIlacDto>();
            }

            return detaylar
                .Where(rd => rd.Ilac != null)
                .GroupBy(rd => new { rd.IlacId, rd.Ilac!.Ad, rd.Ilac.EtkenMadde })
                .Select(g => new EnSikIlacDto
                {
                    IlacId = g.Key.IlacId,
                    IlacAdi = g.Key.Ad,
                    EtkenMadde = g.Key.EtkenMadde,
                    YazilmaSayisi = g.Count(),
                    ToplamAdet = g.Sum(x => x.Adet)
                })
                .OrderByDescending(x => x.YazilmaSayisi)
                .ThenByDescending(x => x.ToplamAdet)
                .Take(adet)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"En sık yazılan ilaçlar listelenirken hata oluştu: {ex.Message}", ex);
        }
    }

    private ReceteRaporDto ReceteDtoDonustur(Recete recete)
    {
        var muayene = recete.Muayene;
        var randevu = muayene?.Randevu;
        var hasta = randevu?.Hasta;
        var doktor = randevu?.Doktor;

        return new ReceteRaporDto
        {
            ReceteId = recete.Id,
            ReceteKodu = recete.ReceteKodu,
            OlusturmaTarihi = recete.OlusturmaTarihi,
            HastaAdSoyad = hasta?.TamAd ?? "-",
            HastaTcKimlik = hasta?.TCKimlik ?? "-",
            HastaKanGrubu = hasta?.KanGrubu ?? "-",
            HastaAlerjiler = string.IsNullOrWhiteSpace(hasta?.Alerjiler) ? "Yok" : hasta.Alerjiler,
            DoktorAdSoyad = doktor?.TamAd ?? "-",
            DoktorUnvan = doktor?.Unvan ?? string.Empty,
            DoktorBrans = doktor?.Brans ?? "-",
            TaniKodu = muayene?.TaniKodu ?? "-",
            Teshis = muayene?.Teshis ?? "-",
            DoktorNotu = muayene?.DoktorNotu ?? string.Empty,
            ReceteAciklama = recete.Aciklama ?? string.Empty,
            Ilaclar = recete.ReceteDetaylari
                .Select(rd => new ReceteIlacRaporDto
                {
                    IlacAdi = rd.Ilac?.Ad ?? "-",
                    Barkod = rd.Ilac?.Barkod ?? "-",
                    EtkenMadde = rd.Ilac?.EtkenMadde ?? "-",
                    Doz = rd.Doz,
                    KullanimSekli = rd.KullanimSekli,
                    Adet = rd.Adet,
                    SureGun = rd.SureGun
                })
                .ToList()
        };
    }
}

