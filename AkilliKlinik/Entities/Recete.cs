namespace AkilliKlinik.Entities;

public class Recete
{
    public int Id { get; set; }

    public int MuayeneId { get; set; }

    public Muayene? Muayene { get; set; }

    public string ReceteKodu { get; set; } = string.Empty;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public string? Aciklama { get; set; }

    public ICollection<ReceteDetay> ReceteDetaylari { get; set; } = new List<ReceteDetay>();
}

