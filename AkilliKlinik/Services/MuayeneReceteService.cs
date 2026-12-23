using System.Globalization;
using AkilliKlinik.Data;
using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKlinik.Services;

public class MuayeneReceteService
{
    private readonly AuditLogService _auditLogService = new();
    private static readonly Dictionary<string, string[]> IlacAlerjiGruplari = new(StringComparer.Ordinal)
    {
        ["penisilin"] = new[] { "penisilin", "amoksisilin", "ampisilin", "klavulanat", "augmentin", "amoklavin", "piperasilin" },
        ["aspirin"] = new[] { "aspirin", "asetilsalisilik", "salisilat", "coraspin", "ecopirin" },
        ["ibuprofen"] = new[] { "ibuprofen", "nurofen", "advil", "dolven" },
        ["nsaii"] = new[] { "nsaii", "nsaid", "aspirin", "asetilsalisilik", "salisilat", "coraspin", "ecopirin", "ibuprofen", "nurofen", "naproksen", "diklofenak", "ketoprofen", "flurbiprofen", "deksketoprofen", "majezik", "arveles" },
        ["sefalosporin"] = new[] { "sefalosporin", "sefuroksim", "seftriakson", "sefaleksin", "sefiksim", "sefaklor" },
        ["sulfonamid"] = new[] { "sulfonamid", "sulfa", "sulfametoksazol", "trimetoprim", "bactrim" },
        ["parasetamol"] = new[] { "parasetamol", "asetaminofen", "parol", "tylol" }
    };

    private static readonly string[] AlerjiGurultuKelimeleri =
    {
        "alerjisi", "alerji", "duyarliligi", "duyarlilik", "hassasiyeti", "reaksiyonu", "intoleransi"
    };

    public string AlerjiKontroluYap(Hasta hasta, IEnumerable<Ilac> secilenIlaclar)
    {
        if (hasta == null || string.IsNullOrWhiteSpace(hasta.Alerjiler) || secilenIlaclar == null)
        {
            return string.Empty;
        }

        string hazirMetin = MetniNormalizeEt(hasta.Alerjiler)
            .Replace(" ve ", ",")
            .Replace(" ile ", ",")
            .Replace(" veya ", ",");

        var alerjiListesi = hazirMetin
            .Split(new[] { ',', ';', '/', '\\', '|', '+', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(AlerjiTeriminiTemizle)
            .Where(a => a.Length >= 3)
            .Distinct()
            .ToList();

        if (!alerjiListesi.Any())
        {
            return string.Empty;
        }

        var uyarilar = new List<string>();

        foreach (var ilac in secilenIlaclar)
        {
            string ilacAd = MetniNormalizeEt(ilac.Ad);
            string etkenMadde = MetniNormalizeEt(ilac.EtkenMadde);

            foreach (var alerji in alerjiListesi)
            {
                bool dogrudanEslesme = ilacAd.Contains(alerji)
                    || etkenMadde.Contains(alerji)
                    || (etkenMadde.Length >= 3 && alerji.Contains(etkenMadde));

                bool grupEslesmesi = false;
                if (!dogrudanEslesme)
                {
                    foreach (var grup in IlacAlerjiGruplari)
                    {
                        bool alerjiGrupta = alerji.Contains(grup.Key) || grup.Value.Any(v => alerji.Contains(v) || v.Contains(alerji));
                        if (!alerjiGrupta)
                        {
                            continue;
                        }

                        if (grup.Value.Any(v => ilacAd.Contains(v) || etkenMadde.Contains(v)))
                        {
                            grupEslesmesi = true;
                            break;
                        }
                    }
                }

                if (dogrudanEslesme || grupEslesmesi)
                {
                    uyarilar.Add($"DİKKAT: Hastanın '{alerji}' alerjisi bulunmaktadır. '{ilac.Ad}' ({ilac.EtkenMadde}) ilacı alerjik reaksiyon riski taşımaktadır!");
                }
            }
        }

        return string.Join(Environment.NewLine, uyarilar.Distinct());
    }

    private static string MetniNormalizeEt(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return string.Empty;
        }

        var sb = new System.Text.StringBuilder(metin.Length);
        foreach (char c in metin)
        {
            sb.Append(c switch
            {
                'İ' or 'I' or 'ı' or 'i' => 'i',
                'Ş' or 'ş' => 's',
                'Ğ' or 'ğ' => 'g',
                'Ü' or 'ü' => 'u',
                'Ö' or 'ö' => 'o',
                'Ç' or 'ç' => 'c',
                _ => char.ToLowerInvariant(c)
            });
        }

        return sb.ToString();
    }

    private static string AlerjiTeriminiTemizle(string hamTerim)
    {
        string temiz = hamTerim.Trim();
        foreach (var kelime in AlerjiGurultuKelimeleri)
        {
            temiz = temiz.Replace(kelime, string.Empty);
        }

        return temiz.Trim(' ', '-', '.', ':', '(', ')');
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

            if (randevu.RandevuTarihi.Date > DateTime.Today)
            {
                return (false, "Gelecek tarihli bir randevu için muayene kaydı oluşturulamaz.", null);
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
                if (receteDetaylari.Any(d => string.IsNullOrWhiteSpace(d.Doz) || string.IsNullOrWhiteSpace(d.KullanimSekli) || d.Adet < 1 || d.SureGun < 1))
                {
                    return (false, "Reçetedeki tüm ilaçlar için doz, kullanım şekli, adet (>=1) ve süre (>=1 gün) bilgileri eksiksiz olmalıdır.", null);
                }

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
                    context.ReceteDetaylari.Add(new ReceteDetay
                    {
                        ReceteId = olusturulanRecete.Id,
                        IlacId = detay.IlacId,
                        Doz = detay.Doz.Trim(),
                        KullanimSekli = detay.KullanimSekli.Trim(),
                        Adet = detay.Adet,
                        SureGun = detay.SureGun
                    });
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
            if (doktorId.HasValue && doktorId.Value <= 0)
            {
                return new List<Recete>();
            }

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

