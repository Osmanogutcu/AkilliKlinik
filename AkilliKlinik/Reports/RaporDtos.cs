namespace AkilliKlinik.Reports;

public class ReceteRaporDto
{
    public int ReceteId { get; set; }
    public string ReceteKodu { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public string HastaAdSoyad { get; set; } = string.Empty;
    public string HastaTcKimlik { get; set; } = string.Empty;
    public string HastaKanGrubu { get; set; } = string.Empty;
    public string HastaAlerjiler { get; set; } = string.Empty;
    public string DoktorAdSoyad { get; set; } = string.Empty;
    public string DoktorUnvan { get; set; } = string.Empty;
    public string DoktorBrans { get; set; } = string.Empty;
    public string TaniKodu { get; set; } = string.Empty;
    public string Teshis { get; set; } = string.Empty;
    public string DoktorNotu { get; set; } = string.Empty;
    public string ReceteAciklama { get; set; } = string.Empty;
    public List<ReceteIlacRaporDto> Ilaclar { get; set; } = new();
}

public class ReceteIlacRaporDto
{
    public string IlacAdi { get; set; } = string.Empty;
    public string Barkod { get; set; } = string.Empty;
    public string EtkenMadde { get; set; } = string.Empty;
    public string Doz { get; set; } = string.Empty;
    public string KullanimSekli { get; set; } = string.Empty;
    public int Adet { get; set; }
    public int SureGun { get; set; }
}

public class BransRandevuIstatistikDto
{
    public string Brans { get; set; } = string.Empty;
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public int BekleyenRandevu { get; set; }
    public int IptalRandevu { get; set; }
}

public class EnSikIlacDto
{
    public int IlacId { get; set; }
    public string IlacAdi { get; set; } = string.Empty;
    public string EtkenMadde { get; set; } = string.Empty;
    public int YazilmaSayisi { get; set; }
    public int ToplamAdet { get; set; }
}

