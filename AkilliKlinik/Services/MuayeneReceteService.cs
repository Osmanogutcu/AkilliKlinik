using System.Globalization;
using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class MuayeneReceteService
{
    private readonly AuditLogService _auditLogService = new();
    public string AlerjiKontroluYap(Hasta hasta, IEnumerable<Ilac> secilenIlaclar)
    {
        if (hasta == null || string.IsNullOrWhiteSpace(hasta.Alerjiler) || secilenIlaclar == null)
        {
            return string.Empty;
        }

        var trCulture = new CultureInfo("tr-TR");
        var alerjiListesi = hasta.Alerjiler
            .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(a => a.Trim().ToLower(trCulture))
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .ToList();

        if (!alerjiListesi.Any())
        {
            return string.Empty;
        }

        var uyarilar = new List<string>();

        foreach (var ilac in secilenIlaclar)
        {
            string ilacAd = (ilac.Ad ?? string.Empty).ToLower(trCulture);
            string etkenMadde = (ilac.EtkenMadde ?? string.Empty).ToLower(trCulture);

            foreach (var alerji in alerjiListesi)
            {
                if (ilacAd.Contains(alerji) || etkenMadde.Contains(alerji)
                    || (!string.IsNullOrWhiteSpace(etkenMadde) && alerji.Contains(etkenMadde)))
                {
                    uyarilar.Add($"DİKKAT: Hastanın '{alerji}' alerjisi bulunmaktadır. '{ilac.Ad}' ({ilac.EtkenMadde}) ilacı alerjik reaksiyon riski taşımaktadır!");
                }
            }
        }

        return string.Join(Environment.NewLine, uyarilar.Distinct());
    }

    public (bool Basarili, string Mesaj, Recete? Recete) MuayeneVeReceteKaydet(
        Muayene muayene,
        List<ReceteDetay> receteDetaylari,
        string? receteAciklama = null)
    {
        try
        {
            using var context = new AppDbContext();
            using var transaction = context.Database.BeginTransaction();

            var randevu = context.Randevular.Find(muayene.RandevuId);
            if (randevu == null)
            {
                return (false, "İlgili randevu kaydı bulunamadı.", null);
            }

            if (randevu.Durum == RandevuDurumu.IptalEdildi)
            {
                return (false, "İptal edilmiş bir randevu için muayene kaydı oluşturulamaz.", null);
            }

            if (randevu.Durum == RandevuDurumu.Tamamlandi || context.Muayeneler.Any(m => m.RandevuId == muayene.RandevuId))
            {
                return (false, "Bu randevuya ait tamamlanmış bir muayene kaydı zaten bulunmaktadır.", null);
            }

            if (string.IsNullOrWhiteSpace(muayene.Teshis))
            {
                return (false, "Teşhis alanı boş bırakılamaz.", null);
            }

            muayene.MuayeneTarihi = DateTime.Now;
            context.Muayeneler.Add(muayene);
            context.SaveChanges();

            Recete? olusturulanRecete = null;

            if (receteDetaylari != null && receteDetaylari.Any())
            {
                string receteKodu = BenzersizReceteKoduUret(context);

                olusturulanRecete = new Recete
                {
                    MuayeneId = muayene.Id,
                    ReceteKodu = receteKodu,
                    OlusturmaTarihi = DateTime.Now,
                    Aciklama = receteAciklama
                };

                context.Receteler.Add(olusturulanRecete);
                context.SaveChanges();

                foreach (var detay in receteDetaylari)
                {
                    detay.ReceteId = olusturulanRecete.Id;
                    detay.Recete = null;
                    detay.Ilac = null;
                    context.ReceteDetaylari.Add(detay);
                }

                context.SaveChanges();
            }

            randevu.Durum = RandevuDurumu.Tamamlandi;
            context.SaveChanges();

            transaction.Commit();

            if (olusturulanRecete != null)
            {
                _auditLogService.LogKaydet("Reçete Oluşturma", $"Muayene Id: {muayene.Id}, Randevu Id: {muayene.RandevuId}, Reçete Kodu: {olusturulanRecete.ReceteKodu}, İlaç Sayısı: {receteDetaylari!.Count}");
            }
            else
            {
                _auditLogService.LogKaydet("Muayene Kaydı", $"Muayene Id: {muayene.Id}, Randevu Id: {muayene.RandevuId}, Teşhis: {muayene.Teshis}");
            }

            string mesaj = olusturulanRecete != null
                ? $"Muayene ve reçete başarıyla kaydedildi. Reçete Kodu: {olusturulanRecete.ReceteKodu}"
                : "Muayene kaydı başarıyla tamamlandı.";

            return (true, mesaj, olusturulanRecete);
        }
        catch (Exception ex)
        {
            return (false, $"Muayene ve reçete kaydedilirken hata oluştu: {ex.Message}", null);
        }
    }

    private string BenzersizReceteKoduUret(AppDbContext context)
    {
        string kod;
        do
        {
            string rastgele = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            kod = $"RCT-{DateTime.Now:yyyyMMdd}-{rastgele}";
        } while (context.Receteler.Any(r => r.ReceteKodu == kod));

        return kod;
    }

    public List<Ilac> TumIlaclariGetir()
    {
        try
        {
            using var context = new AppDbContext();
            var repository = new Repository<Ilac>(context);
            return repository.GetAll();
        }
        catch (Exception ex)
        {
            throw new Exception($"İlaç listesi getirilirken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<Muayene> HastaGecmisMuayeneleriniGetir(int hastaId)
    {
        try
        {
            using var context = new AppDbContext();
            return context.Muayeneler
                .Include(m => m.Randevu)
                    .ThenInclude(r => r!.Doktor)
                .Include(m => m.Receteler)
                    .ThenInclude(rc => rc.ReceteDetaylari)
                        .ThenInclude(rd => rd.Ilac)
                .AsNoTracking()
                .Where(m => m.Randevu != null && m.Randevu.HastaId == hastaId)
                .OrderByDescending(m => m.MuayeneTarihi)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Hasta geçmiş muayeneleri getirilirken hata oluştu: {ex.Message}", ex);
        }
    }

    public Recete? ReceteGetir(int receteId)
    {
        try
        {
            using var context = new AppDbContext();
            return context.Receteler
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
        }
        catch (Exception ex)
        {
            throw new Exception($"Reçete bilgisi getirilirken hata oluştu: {ex.Message}", ex);
        }
    }

    public List<Recete> TumReceteleriGetir(int? doktorId = null)
    {
        try
        {
            using var context = new AppDbContext();
            IQueryable<Recete> sorgu = context.Receteler
                .Include(r => r.Muayene)
                    .ThenInclude(m => m!.Randevu)
                        .ThenInclude(rn => rn!.Hasta)
                .Include(r => r.Muayene)
                    .ThenInclude(m => m!.Randevu)
                        .ThenInclude(rn => rn!.Doktor)
                .Include(r => r.ReceteDetaylari)
                    .ThenInclude(rd => rd.Ilac)
                .AsNoTracking();

            if (doktorId.HasValue)
            {
                sorgu = sorgu.Where(r => r.Muayene != null && r.Muayene.Randevu != null && r.Muayene.Randevu.DoktorId == doktorId.Value);
            }

            return sorgu
                .OrderByDescending(r => r.OlusturmaTarihi)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Reçete listesi getirilirken hata oluştu: {ex.Message}", ex);
        }
    }
}

