namespace AkilliKlinik.Entities;

public abstract class Kisi
{
    private string _tcKimlik = string.Empty;

    public int Id { get; set; }

    public string TCKimlik
    {
        get => _tcKimlik;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 11 || !value.All(char.IsDigit))
            {
                throw new ArgumentException("TC Kimlik numarası 11 haneli olmalı ve sadece rakamlardan oluşmalıdır.");
            }

            _tcKimlik = value;
        }
    }

    public string Ad { get; set; } = string.Empty;

    public string Soyad { get; set; } = string.Empty;

    public string Telefon { get; set; } = string.Empty;

    public DateTime DogumTarihi { get; set; }

    public string TamAd => $"{Ad} {Soyad}".Trim();

    public abstract string RolBilgisiGetir();
}

