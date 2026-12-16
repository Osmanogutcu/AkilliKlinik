namespace AkilliKlinik.Entities;

public class Ilac
{
    public int Id { get; set; }

    public string Barkod { get; set; } = string.Empty;

    public string Ad { get; set; } = string.Empty;

    public string EtkenMadde { get; set; } = string.Empty;

    public ICollection<ReceteDetay> ReceteDetaylari { get; set; } = new List<ReceteDetay>();
}

