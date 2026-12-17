namespace AkilliKlinik.Entities;

public class IslemLog
{
    public int Id { get; set; }

    public string KullaniciAdi { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public string IslemTuru { get; set; } = string.Empty;

    public string Detay { get; set; } = string.Empty;

    public DateTime Tarih { get; set; } = DateTime.Now;
}

