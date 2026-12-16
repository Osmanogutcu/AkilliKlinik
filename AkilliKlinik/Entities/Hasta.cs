namespace AkilliKlinik.Entities;

public class Hasta : Kisi
{
    public string KanGrubu { get; set; } = string.Empty;

    public string? Alerjiler { get; set; }

    public string? KronikHastaliklar { get; set; }

    public string SigortaTuru { get; set; } = string.Empty;

    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

    public override string RolBilgisiGetir()
    {
        return $"Hasta - {TamAd} (Kan Grubu: {KanGrubu})";
    }
}

