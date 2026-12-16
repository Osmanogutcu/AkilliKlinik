namespace AkilliKlinik.Entities;

public class Randevu
{
    public int Id { get; set; }

    public int HastaId { get; set; }

    public Hasta? Hasta { get; set; }

    public int DoktorId { get; set; }

    public Doktor? Doktor { get; set; }

    public DateTime RandevuTarihi { get; set; }

    public string? Sikayet { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    public Muayene? Muayene { get; set; }
}

