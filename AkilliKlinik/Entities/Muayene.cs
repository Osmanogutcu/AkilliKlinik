namespace AkilliKlinik.Entities;

public class Muayene
{
    public int Id { get; set; }

    public int RandevuId { get; set; }

    public Randevu? Randevu { get; set; }

    public string TaniKodu { get; set; } = string.Empty;

    public string Teshis { get; set; } = string.Empty;

    public string? DoktorNotu { get; set; }

    public DateTime MuayeneTarihi { get; set; } = DateTime.Now;

    public ICollection<Recete> Receteler { get; set; } = new List<Recete>();
}

