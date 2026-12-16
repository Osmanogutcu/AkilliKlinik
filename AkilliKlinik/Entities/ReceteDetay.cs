namespace AkilliKlinik.Entities;

public class ReceteDetay
{
    public int Id { get; set; }

    public int ReceteId { get; set; }

    public Recete? Recete { get; set; }

    public int IlacId { get; set; }

    public Ilac? Ilac { get; set; }

    public string Doz { get; set; } = string.Empty;

    public string KullanimSekli { get; set; } = string.Empty;

    public int Adet { get; set; } = 1;

    public int SureGun { get; set; }
}

