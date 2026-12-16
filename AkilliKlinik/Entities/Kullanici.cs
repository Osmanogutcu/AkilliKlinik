namespace AkilliKlinik.Entities;

public class Kullanici
{
    public int Id { get; set; }

    public string KullaniciAdi { get; set; } = string.Empty;

    public string Sifre { get; set; } = string.Empty;

    public KullaniciRolu Rol { get; set; }

    public int? DoktorId { get; set; }

    public Doktor? Doktor { get; set; }
}

