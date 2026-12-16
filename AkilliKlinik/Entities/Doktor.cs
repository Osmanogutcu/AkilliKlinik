namespace AkilliKlinik.Entities;

public class Doktor : Kisi
{
    public string Unvan { get; set; } = string.Empty;

    public string Brans { get; set; } = string.Empty;

    public string OdaNo { get; set; } = string.Empty;

    public decimal MuayeneUcreti { get; set; }

    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

    public override string RolBilgisiGetir()
    {
        return $"{Unvan} {TamAd} - {Brans} (Oda: {OdaNo})";
    }
}

